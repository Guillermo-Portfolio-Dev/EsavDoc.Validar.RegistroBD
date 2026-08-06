using EsavDoc.Validar.BD.Be.GuiaRemision;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.GuiaRemision;
using System;
using System.Globalization;
using System.Transactions;

namespace EsavDocValidar.BD.Br.GuiaRemision
{
    public class brGuiaRemision : brGenerico
    {
        public bool Guardar(beGuiaRemisionObjv2 oGuiaRemision)
        {
            bool status = false;
            string Numero = "";

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (connApi)
                    {

                        connApi.Open();
                        //status = new daGuiaRemision().Guardar(conn, oGuiaRemision, out IdGuiaRemision, out Numero);
                        status = new daGuiaRemisionV2().Guardar(connApi, oGuiaRemision.eRemitente);
                        Numero = oGuiaRemision.eRemitente.numero.ToString();
                        if (status && (oGuiaRemision.eRemitente.motivoTraslado == "03" || oGuiaRemision.eRemitente.motivoTraslado == "13"))
                        {
                            int numero = int.Parse(Numero);
                            status = new daGuiaRemisionComprador().Guardar(connApi,
                                oGuiaRemision.eRemitente.rucEmisor, oGuiaRemision.eRemitente.serie,
                                numero, oGuiaRemision.eRemitente.razonSocialComprador,
                                oGuiaRemision.eRemitente.nroDocumentoComprador,
                                oGuiaRemision.eRemitente.tipoDocumentoCompradorText,
                                oGuiaRemision.eRemitente.tipoDocumentoComprador);
                        }
                        //Ingreso de Documentos Relacionados.
                        if (status)
                        {
                            if (oGuiaRemision.lDocRel != null && oGuiaRemision.lDocRel.Count > 0)
                            {
                                foreach (GuiaRemisionDocumentoRelacionado item in oGuiaRemision.lDocRel)
                                {
                                    item.rucEmisor = oGuiaRemision.eRemitente.rucEmisor;
                                    item.serie = oGuiaRemision.eRemitente.serie;
                                    item.numero = int.Parse(Numero);
                                    //item.IdGuiaRemision = IdGuiaRemision;
                                    status = new daGuiaRemisionDocumentoRelacionadoV2().Guardar(connApi, item);
                                    if (!status) scope.Dispose();
                                }
                            }
                        }

                        //Ingreso de Conductores
                        if (status)
                        {
                            if (oGuiaRemision.lConductor != null && oGuiaRemision.lConductor.Count > 0)
                            {
                                foreach (GuiaRemisionConductor item in oGuiaRemision.lConductor)
                                {
                                    item.rucEmisor = oGuiaRemision.eRemitente.rucEmisor;
                                    item.serie = oGuiaRemision.eRemitente.serie;
                                    item.numero = int.Parse(Numero);
                                    //item.IdGuiaRemision = IdGuiaRemision;
                                    status = new daGuiaRemisionConductorV2().Guardar(connApi, item);
                                    if (!status) scope.Dispose();
                                }
                            }
                        }

                        //Ingreso de Vehículos
                        if (status)
                        {
                            if (oGuiaRemision.lVehiculo != null && oGuiaRemision.lVehiculo.Count > 0)
                            {
                                foreach (GuiaRemisionVehiculo item in oGuiaRemision.lVehiculo)
                                {
                                    item.rucEmisor = oGuiaRemision.eRemitente.rucEmisor;
                                    item.serie = oGuiaRemision.eRemitente.serie;
                                    item.numero = int.Parse(Numero);
                                    //item.IdGuiaRemision = IdGuiaRemision;
                                    status = new daGuiaRemisionVehiculoV2().Guardar(connApi, item);
                                    if (!status) scope.Dispose();
                                }
                            }
                        }

                        //Ingreso de Items
                        if (status)
                        {
                            if (oGuiaRemision.lDetalleBien != null)
                            {
                                foreach (GuiaRemisionDetalle item in oGuiaRemision.lDetalleBien)
                                {
                                    item.IdEmisor = oGuiaRemision.eRemitente.rucEmisor;
                                    item.Serie = oGuiaRemision.eRemitente.serie;
                                    item.Numero = int.Parse(Numero);
                                    //item.IdGuiaRemision = IdGuiaRemision;
                                    status = new daGuiaRemisionDetalleV2().Guardar(connApi, item);
                                    if (!status) scope.Dispose();
                                }
                            }
                        }

                        if (status)
                        {
                            //Ingreso de Campos Adicionales
                            if (oGuiaRemision.lCampoAdicional != null)
                            {
                                foreach (EmisorCampoAdicionalRegistro item in oGuiaRemision.lCampoAdicional)
                                {
                                    item.idEmisor = oGuiaRemision.eRemitente.rucEmisor;
                                    item.serie = oGuiaRemision.eRemitente.serie;
                                    item.numero = int.Parse(Numero);
                                    //item.IdDocumento = IdGuiaRemision;
                                    status = new daEmisorCampoAdicionalRegistroV2().Guardar(connApi, item);

                                    if (!status)
                                    {
                                        scope.Dispose();
                                        break;
                                    }
                                }
                            }
                        }

                        if (status) scope.Complete();

                        connApi.Dispose();
                        connApi.Close();
                    }
                }

                //Objeto a enviar en Cola
                oGuiaRemision.eRemitente.numero = int.Parse(Numero);
                string fecha1 = oGuiaRemision.eRemitente.fechaEmision.Substring(0, 10);
                DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));

                //beGuiaRemisionObjv2 _objCola = new beGuiaRemisionObjv2() { eRemitente = oGuiaRemision.eRemitente, lDocRel = oGuiaRemision.lDocRel, lOrdenCompra = oGuiaRemision.lOrdenCompra, lVehiculo = oGuiaRemision.lVehiculo, lConductor = oGuiaRemision.lConductor, lDetalleBien = oGuiaRemision.lDetalleBien, lCampoAdicional = oGuiaRemision.lCampoAdicional };

                var nombre = $"{oGuiaRemision.eRemitente.rucEmisor}-{oGuiaRemision.eRemitente.tipoDocEmision}-{oGuiaRemision.eRemitente.serie}-{oGuiaRemision.eRemitente.numero}";
                var ruta = $"PE/{oGuiaRemision.eRemitente.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oGuiaRemision.eRemitente.tipoDocEmision}/{nombre}";

                //System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                //_ = SubirJson(ruta, $"{nombre}.json", new MemoryStream(Ansi1252.GetBytes(new JavaScriptSerializer().Serialize(_objCola))));
                _ = EnviarCola($"{ruta}/{nombre}.json", oGuiaRemision.eRemitente.tipoDocEmision);

            }
            catch (Exception ex)
            {
                status = false;
                string mensaje = ex.ToString();

                if (mensaje.Contains("Execution Timeout Expired") || mensaje.Contains("Operation cancelled by user"))
                {
                    string fecha1 = oGuiaRemision.eRemitente.fechaEmision.Substring(0, 10);
                    DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
                    var nombre = $"{oGuiaRemision.eRemitente.rucEmisor}-{oGuiaRemision.eRemitente.tipoDocEmision}-{oGuiaRemision.eRemitente.serie}-{oGuiaRemision.eRemitente.numero}";
                    var ruta = $"PE/{oGuiaRemision.eRemitente.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oGuiaRemision.eRemitente.tipoDocEmision}/{nombre}";
                    _ = NoRegistradoenBD($"{oGuiaRemision.eRemitente.rucEmisor}-{oGuiaRemision.eRemitente.serie}-{oGuiaRemision.eRemitente.numero}");

                    _ = ReenvioColaBD($"{ruta}/{nombre}.json", oGuiaRemision.eRemitente.tipoDocEmision);

                }
                _ = LogAsync("brGuiaRemitentev2-Guardar", ex);
            }
            finally
            {
                if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
            }


            return status;
        }
    }
}
