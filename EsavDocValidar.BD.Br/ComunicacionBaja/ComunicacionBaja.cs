using EsavDoc.Validar.BD.Be.ComunicacionBaja;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.ComunicacionBaja;
using System;
using System.IO;
using System.Threading.Tasks;
using System.Transactions;
using System.Web.Script.Serialization;

namespace EsavDocValidar.BD.Br.ComunicacionBaja
{
    public class brComunicacionBaja : brGenerico
    {
        public bool Guardar(beComunicacionBajaObj oAnulacion, out string Numero)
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
                        status = new daComunicacionBaja().Guardar(connApi, oAnulacion.eCabBaja, oAnulacion.eCabBaja.tipoDocEmision, out Numero);
                        if (status)
                        {
                            foreach (var item in oAnulacion.eDocBaja)
                            {
                                item.Ca01_Id = oAnulacion.eCabBaja.tipoDocEmision;
                                item.tipoDocEmision = oAnulacion.eCabBaja.codigoTipoDocElec;
                                item.SerieCabecera = oAnulacion.eCabBaja.serie;
                                item.NumeroCabecera = Numero;
                                item.rucEmisor = oAnulacion.eCabBaja.rucEmisor;
                                status = new daComunicacionBajaDetalle().Guardar(connApi, item);
                                if (!status) break;
                            }

                        }
                        if (status) scope.Complete();

                        connApi.Dispose();
                        connApi.Close();

                    }
                }
                //Objeto a enviar en Cola
                oAnulacion.eCabBaja.numero = int.Parse(Numero);
                /*F_emision*/
                oAnulacion.eCabBaja.fechaEmision = oAnulacion.eCabBaja.fechaEmision;
                /*F_emision_Documento*/
                oAnulacion.eCabBaja.FechaEmisionDocumentos = oAnulacion.eCabBaja.FechaEmisionDocumentos;

                beComunicacionBajaObj _objCola = new beComunicacionBajaObj() { eCabBaja = oAnulacion.eCabBaja, eDocBaja = oAnulacion.eDocBaja };
                //var nombre = $"{oAnulacion.eCabBaja.rucEmisor}-{oAnulacion.eCabBaja.tipoDocEmision}-{oAnulacion.eCabBaja.serie}-{Numero}";
                //var ruta = $"PE/{oAnulacion.eCabBaja.rucEmisor}/{oAnulacion.eCabBaja.fechaEmision.Year}/{oAnulacion.eCabBaja.fechaEmision.Month}/{oAnulacion.eCabBaja.fechaEmision.Day}/{oAnulacion.eCabBaja.tipoDocEmision}/{nombre}";
                var nombre = $"{oAnulacion.eCabBaja.rucEmisor}-{oAnulacion.eCabBaja.tipoDocEmision}-{oAnulacion.eCabBaja.serie}-{Numero}";
                var ruta = $"PE/{oAnulacion.eCabBaja.rucEmisor}/{DateTime.Now.Year}/{DateTime.Now.Month}/{DateTime.Now.Day}/{oAnulacion.eCabBaja.tipoDocEmision}/{nombre}";

                System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                _ = SubirJson(ruta, $"{nombre}.json", new MemoryStream(Ansi1252.GetBytes(new JavaScriptSerializer().Serialize(_objCola))));
                _ = EnviarCola($"{ruta}/{nombre}.json", oAnulacion.eCabBaja.tipoDocEmision.ToLower());
            }
            catch (Exception ex)
            {
                status = false;
                string mensaje = ex.ToString();

                if (mensaje.Contains("Execution Timeout Expired") || mensaje.Contains("Operation cancelled by user"))
                {
                    var nombre = $"{oAnulacion.eCabBaja.rucEmisor}-{oAnulacion.eCabBaja.tipoDocEmision}-{oAnulacion.eCabBaja.serie}-{Numero}";
                    var ruta_ = $"PE/{oAnulacion.eCabBaja.rucEmisor}/{DateTime.Now.Year}/{DateTime.Now.Month}/{DateTime.Now.Day}/{oAnulacion.eCabBaja.tipoDocEmision}/{nombre}";
                    _ = NoRegistradoenBD($"{oAnulacion.eCabBaja.rucEmisor}-{oAnulacion.eCabBaja.serie}-{oAnulacion.eCabBaja.numero}");
                    _ = ReenvioColaBD($"{ruta_}/{nombre}.json", oAnulacion.eCabBaja.tipoDocEmision);
                }
                _ = LogAsync("GuardarAnulacion", ex);
            }
            finally
            {
                if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
            }

            return status;
        }
        public async Task<bool> Guardar_(beComunicacionBajaObj oAnulacion)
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
                        status = new daComunicacionBaja().Guardar(connApi, oAnulacion.eCabBaja, oAnulacion.eCabBaja.tipoDocEmision, out Numero);
                        if (status)
                        {
                            foreach (var item in oAnulacion.eDocBaja)
                            {
                                item.Ca01_Id = oAnulacion.eCabBaja.tipoDocEmision;
                                item.tipoDocEmision = oAnulacion.eCabBaja.codigoTipoDocElec;
                                item.SerieCabecera = oAnulacion.eCabBaja.serie;
                                item.NumeroCabecera = Numero;
                                item.rucEmisor = oAnulacion.eCabBaja.rucEmisor;
                                status = new daComunicacionBajaDetalle().Guardar(connApi, item);
                                if (!status) break;
                            }

                        }
                        if (status) scope.Complete();

                        connApi.Dispose();
                        connApi.Close();

                    }
                }
                //Objeto a enviar en Cola
                oAnulacion.eCabBaja.numero = int.Parse(Numero);
                /*F_emision*/
                oAnulacion.eCabBaja.fechaEmision = oAnulacion.eCabBaja.fechaEmision;
                /*F_emision_Documento*/
                oAnulacion.eCabBaja.FechaEmisionDocumentos = oAnulacion.eCabBaja.FechaEmisionDocumentos;

                beComunicacionBajaObj _objCola = new beComunicacionBajaObj() { eCabBaja = oAnulacion.eCabBaja, eDocBaja = oAnulacion.eDocBaja };
                //var nombre = $"{oAnulacion.eCabBaja.rucEmisor}-{oAnulacion.eCabBaja.tipoDocEmision}-{oAnulacion.eCabBaja.serie}-{Numero}";
                //var ruta = $"PE/{oAnulacion.eCabBaja.rucEmisor}/{oAnulacion.eCabBaja.fechaEmision.Year}/{oAnulacion.eCabBaja.fechaEmision.Month}/{oAnulacion.eCabBaja.fechaEmision.Day}/{oAnulacion.eCabBaja.tipoDocEmision}/{nombre}";
                var nombre = $"{oAnulacion.eCabBaja.rucEmisor}-{oAnulacion.eCabBaja.tipoDocEmision}-{oAnulacion.eCabBaja.serie}-{Numero}";
                var ruta = $"PE/{oAnulacion.eCabBaja.rucEmisor}/{DateTime.Now.Year}/{DateTime.Now.Month}/{DateTime.Now.Day}/{oAnulacion.eCabBaja.tipoDocEmision}/{nombre}";

                System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                _ = SubirJson(ruta, $"{nombre}.json", new MemoryStream(Ansi1252.GetBytes(new JavaScriptSerializer().Serialize(_objCola))));
                _ = EnviarCola($"{ruta}/{nombre}.json", oAnulacion.eCabBaja.tipoDocEmision.ToLower());
            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("GuardarAnulacion", ex);
            }
            finally
            {
                if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
            }

            return status;
        }
    }
}
