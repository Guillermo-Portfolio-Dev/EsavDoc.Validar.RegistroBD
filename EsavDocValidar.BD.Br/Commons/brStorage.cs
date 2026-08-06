using EsavDoc.Validar.BD.Be.Commons;
using Microsoft.Azure.Cosmos.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EsavDocValidar.BD.Br.Commons
{
    public class brStorage : brGenerico
    {
        private void LogError(string mensaje, Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {mensaje}");
            Console.WriteLine($"Detalles: {ex}");
            Console.ResetColor();
        }
        public static CloudTable TablaEsavdoc(string tabla)
        {
            var account = CloudStorageAccount.Parse(ConnStorage);
            var client = account.CreateCloudTableClient();
            client.GetTableReference(tabla).CreateIfNotExists();
            return client.GetTableReference(tabla);
        }
        public async Task<bool> InsertarOActualizarTabla(CloudTable table, DynamicTableEntity dato)
        {
            bool data = false;
            try
            {
                _ = await table.CreateIfNotExistsAsync();
                Type _type = dato.GetType();
                var entity = new DynamicTableEntity();
                TableOperation insertOperation = TableOperation.InsertOrMerge(dato);
                table.ExecuteAsync(insertOperation).Wait();
                data = true;
            }
            catch (Exception ex)
            {
                _ = LogAsync("InsertarOActualizarTabla", ex);
            }
            return data;
        }
        public void EliminarRegistroTabla(CloudTable table, string partitionKey, string rowKey, string etag)
        {
            try
            {
                table.Execute(TableOperation.Delete(new TableEntity(partitionKey, rowKey) { ETag = etag }));
            }
            catch (Exception ex)
            {
                _ = LogAsync("EliminarRegistroTabla", ex);
            }
        }
        public void EliminarRegistrosPorColumnas(string tabla, string column1, string value1, string column2 = null, string value2 = null)
        {
            try
            {
                var table = TablaEsavdoc(tabla);

                string filter1 = TableQuery.GenerateFilterCondition(column1, QueryComparisons.Equal, value1);
                string combinedFilter = filter1;

                if (!string.IsNullOrEmpty(column2) && !string.IsNullOrEmpty(value2))
                {
                    string filter2 = TableQuery.GenerateFilterCondition(column2, QueryComparisons.Equal, value2);
                    combinedFilter = TableQuery.CombineFilters(filter1, TableOperators.And, filter2);
                }

                TableQuery<DynamicTableEntity> query = new TableQuery<DynamicTableEntity>().Where(combinedFilter);
                var entities = table.ExecuteQuery(query);

                foreach (var entity in entities)
                {
                    var deleteOperation = TableOperation.Delete(entity);
                    table.Execute(deleteOperation);
                }
            }
            catch (Exception ex)
            {
                _ = LogAsync("EliminarRegistrosPorDosColumnas", ex);
            }
        }
        public static List<DynamicTableEntity> ObtenerRegistros(CloudTable table)
        {
            var allEntities = new List<DynamicTableEntity>();
            TableQuery<DynamicTableEntity> projectionQuery = new TableQuery<DynamicTableEntity>();
            TableContinuationToken token = null;

            do
            {
                var segment = table.ExecuteQuerySegmented(projectionQuery, token);
                token = segment.ContinuationToken;
                allEntities.AddRange(segment.Results);
            } while (token != null); // Continuar si hay más entidades

            return allEntities;
        }
        public async Task GuardarAnulacionEnStorage(
                string correlativoTxt, string tipoDoc, string[] lineas, string[] cabecera, string[] nametxt, DateTime fechaRecepcion)
        {
            if (nametxt == null || nametxt.Length == 0)
                throw new ArgumentException("El parámetro 'nametxt' no puede estar vacío.");

            string nombreArchivoTxt = nametxt.Last();

            var entidad = new DynamicTableEntity
            {
                PartitionKey = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                RowKey = nombreArchivoTxt
            };

            entidad.Properties.Add("TipoDoc", new EntityProperty(tipoDoc));
            entidad.Properties.Add("Lineas", new EntityProperty(string.Join("~", lineas)));
            entidad.Properties.Add("Cabecera", new EntityProperty(string.Join("|", cabecera)));
            entidad.Properties.Add("NameTxt", new EntityProperty(string.Join("\\", nametxt)));
            entidad.Properties.Add("FechaRegistro", new EntityProperty(DateTime.UtcNow.ToString("o")));

            var tabla = TablaEsavdoc("ANULACIONES");
            if (tabla != null)
            {
                await InsertarOActualizarTabla(tabla, entidad);
            }
            else
            {
                throw new Exception("No se pudo obtener la tabla ANULACIONES");
            }
        }

        public async Task<List<AnulacionEntity>> ObtenerAnulacionesPendientes()
        {
            var tabla = TablaEsavdoc("ANULACIONES");
            if (tabla == null)
                throw new Exception("No se pudo obtener la tabla ANULACIONES.");

            TableQuery<DynamicTableEntity> consulta = new TableQuery<DynamicTableEntity>();
            var resultados = await tabla.ExecuteQuerySegmentedAsync(consulta, null);

            List<AnulacionEntity> anulacionesPendientes = new List<AnulacionEntity>();

            foreach (var entidad in resultados.Results)
            {
                if (entidad.Properties.TryGetValue("FechaRegistro", out EntityProperty fechaProp) &&
                    DateTime.TryParse(fechaProp.StringValue, out DateTime fechaRegistro))
                {
                    if ((DateTime.UtcNow - fechaRegistro).TotalMinutes >= 45)
                    {
                        string correlativo = entidad.RowKey; // Usamos RowKey como correlativo

                        anulacionesPendientes.Add(new AnulacionEntity
                        {
                            Correlativo = correlativo,
                            FechaRecepcion = fechaRegistro,
                            EntidadOriginal = entidad
                        });
                    }
                }
            }

            return anulacionesPendientes;
        }
        public async Task EliminarAnulacionProcesada(DynamicTableEntity entidad)
        {
            var tabla = TablaEsavdoc("ANULACIONES");
            if (tabla != null)
            {
                TableOperation deleteOperation = TableOperation.Delete(entidad);
                await tabla.ExecuteAsync(deleteOperation);
                LogMensaje($"Anulación eliminada de la tabla: {entidad.RowKey}", ConsoleColor.Green);
            }
        }

    }
}
