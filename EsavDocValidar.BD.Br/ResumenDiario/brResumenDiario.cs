using EsavDoc.Validar.BD.Be.ResumenDiario;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.ResumenDiario;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Script.Serialization;

namespace EsavDocValidar.BD.Br.ResumenDiario
{
    public class brResumenDiario : brGenerico
    {
        public bool Guardar(beResumenDiarioObj oResumenDiario, out string Numero)
        {
            bool status = false;
            Numero = "";

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (connApi)
                    {

                        connApi.Open();
                        status = new daResumenDiario().Guardar(connApi, oResumenDiario.eCabBaja, out Numero);

                        //Ingreso de Items
                        if (status)
                        {
                            if (oResumenDiario.eDocBaja != null)
                            {
                                foreach (beResumenDiarioDetalle item in oResumenDiario.eDocBaja)
                                {
                                    item.NumeroResumen = int.Parse(Numero);
                                    status = new daResumenDiarioDetalle().Guardar(connApi, item);
                                    if (!status) break;
                                }
                            }
                        }

                        if (status) scope.Complete();

                        connApi.Dispose();
                        connApi.Close();
                    }
                }
                //Objeto a enviar en Cola
                oResumenDiario.eCabBaja.numero = Convert.ToInt32(Numero);
                oResumenDiario.eCabBaja.fechaEmision = oResumenDiario.eCabBaja.fechaEmision;
                oResumenDiario.eCabBaja.FechaDocumento = oResumenDiario.eCabBaja.FechaDocumento;


                beResumenDiarioObj _objCola = new beResumenDiarioObj() { eCabBaja = oResumenDiario.eCabBaja, eDocBaja = oResumenDiario.eDocBaja };
                var nombre = $"{oResumenDiario.eCabBaja.rucEmisor}-{oResumenDiario.eCabBaja.tipoDocEmision}-{oResumenDiario.eCabBaja.serie}-{oResumenDiario.eCabBaja.numero}";
                var ruta = $"PE/{oResumenDiario.eCabBaja.rucEmisor}/{DateTime.Now.Year}/{DateTime.Now.Month}/{DateTime.Now.Day}/{oResumenDiario.eCabBaja.tipoDocEmision}/{nombre}";

                //System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                //_ = SubirJson(ruta, $"{nombre}.json", new MemoryStream(Ansi1252.GetBytes(new JavaScriptSerializer().Serialize(_objCola))));

                System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                _ = SubirJson(ruta, $"{nombre}.json", new MemoryStream(Ansi1252.GetBytes(new JavaScriptSerializer().Serialize(_objCola))));
                _ = EnviarCola($"{ruta}/{nombre}.json", oResumenDiario.eCabBaja.tipoDocEmision.ToLower());
            }
            catch (Exception ex)
            {
                status = false;
                string mensaje = ex.ToString();

                if (mensaje.Contains("Execution Timeout Expired") || mensaje.Contains("Operation cancelled by user"))
                {
                    var nombre = $"{oResumenDiario.eCabBaja.rucEmisor}-{oResumenDiario.eCabBaja.tipoDocEmision}-{oResumenDiario.eCabBaja.serie}-{oResumenDiario.eCabBaja.numero}";
                    var ruta_ = $"PE/{oResumenDiario.eCabBaja.rucEmisor}/{DateTime.Now.Year}/{DateTime.Now.Month}/{DateTime.Now.Day}/{oResumenDiario.eCabBaja.tipoDocEmision}/{nombre}";
                    _ = NoRegistradoenBD($"{oResumenDiario.eCabBaja.rucEmisor}-{oResumenDiario.eCabBaja.serie}-{oResumenDiario.eCabBaja.serie}");
                    _ = ReenvioColaBD($"{ruta_}/{nombre}.json", oResumenDiario.eCabBaja.tipoDocEmision);
                }
                _ = LogAsync("GuardarResumenDiario", ex);
            }
            finally
            {
                if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
            }
            return status;
        }
        public async Task<bool> Guardar_(beResumenDiarioObj oResumenDiario)
        {
            bool status = false;
            string Numero = "";

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (connApi)
                    {

                        await connApi.OpenAsync();
                        status = new daResumenDiario().Guardar(connApi, oResumenDiario.eCabBaja, out Numero);

                        //Ingreso de Items
                        if (status)
                        {
                            if (oResumenDiario.eDocBaja != null)
                            {
                                foreach (beResumenDiarioDetalle item in oResumenDiario.eDocBaja)
                                {
                                    item.NumeroResumen = int.Parse(Numero);
                                    status = new daResumenDiarioDetalle().Guardar(connApi, item);
                                    if (!status) break;
                                }
                            }
                        }

                        if (status) scope.Complete();

                        connApi.Dispose();
                        connApi.Close();
                    }
                }
                //Objeto a enviar en Cola
                oResumenDiario.eCabBaja.numero = Convert.ToInt32(Numero);
                oResumenDiario.eCabBaja.fechaEmision = oResumenDiario.eCabBaja.fechaEmision;
                oResumenDiario.eCabBaja.FechaDocumento = oResumenDiario.eCabBaja.FechaDocumento;


                beResumenDiarioObj _objCola = new beResumenDiarioObj() { eCabBaja = oResumenDiario.eCabBaja, eDocBaja = oResumenDiario.eDocBaja };
                var nombre = $"{oResumenDiario.eCabBaja.rucEmisor}-{oResumenDiario.eCabBaja.tipoDocEmision}-{oResumenDiario.eCabBaja.serie}-{oResumenDiario.eCabBaja.numero}";
                var ruta = $"PE/{oResumenDiario.eCabBaja.rucEmisor}/{DateTime.Now.Year}/{DateTime.Now.Month}/{DateTime.Now.Day}/{oResumenDiario.eCabBaja.tipoDocEmision}/{nombre}";

                //System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                //_ = SubirJson(ruta, $"{nombre}.json", new MemoryStream(Ansi1252.GetBytes(new JavaScriptSerializer().Serialize(_objCola))));

                System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                _ = SubirJson(ruta, $"{nombre}.json", new MemoryStream(Ansi1252.GetBytes(new JavaScriptSerializer().Serialize(_objCola))));
                _ = EnviarCola($"{ruta}/{nombre}.json", oResumenDiario.eCabBaja.tipoDocEmision.ToLower());
            }
            catch (Exception ex)
            {
                status = false;
                using (StreamWriter log = new StreamWriter(ruta, true))
                {
                    log.WriteLine(DateTime.Now.ToString());
                    log.WriteLine("brResumenDiario - Insertar");
                    log.WriteLine(ex.Message);
                    log.WriteLine(ex.StackTrace);
                    log.WriteLine("-----------------------------------");
                }
            }
            finally
            {
                if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
            }
            return status;
        }
    }
}
