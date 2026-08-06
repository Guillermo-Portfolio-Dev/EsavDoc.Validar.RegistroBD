using EsavDoc.Validar.BD.Be.GuiaRemision;
using EsavDoc.Validar.BD.Be.GuiaRemisionTransportista;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.GuiaRemision;
using EsavDocValidar.BD.Da.GuiaRemisionTransportista;
using System;
using System.Globalization;
using System.Transactions;

namespace EsavDocValidar.BD.Br.GuiaRemisionTransportista
{
    public class brGuiaTransportista : brGenerico
    {
        public bool Guardar(beGuiaTransportistaObj oGuiaTransportista)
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
                        status = new daGuiaTransportistaV2().Guardar(connApi, oGuiaTransportista.eTransportista);
                        Numero = oGuiaTransportista.eTransportista.numero.ToString();
                        if (status)
                        {
                            if (oGuiaTransportista.eTransportista.idSubContrata != null)
                            {
                                oGuiaTransportista.eTransportista.numero = int.Parse(Numero);
                                status = new daGuiaTransportistaV2().GuardarSub(connApi, oGuiaTransportista.eTransportista.rucEmisor, oGuiaTransportista.eTransportista.serie, oGuiaTransportista.eTransportista.numero, oGuiaTransportista.eTransportista.tipoDocumentSubContrata, oGuiaTransportista.eTransportista.nroDocumentoSubContrata, oGuiaTransportista.eTransportista.razonSocialSubContrata);
                            }
                            if (oGuiaTransportista.eTransportista.esPagadorFlete != null)
                            {
                                oGuiaTransportista.eTransportista.numero = int.Parse(Numero);
                                status = new daGuiaTransportistaV2().GuardarPagoTransporte(connApi, oGuiaTransportista.eTransportista.rucEmisor, oGuiaTransportista.eTransportista.serie, oGuiaTransportista.eTransportista.numero, oGuiaTransportista.eTransportista.nroDocumentoComprador, oGuiaTransportista.eTransportista.tipoDocumentoComprador, oGuiaTransportista.eTransportista.razonSocialComprador);
                            }

                        }


                        if (status)
                        {
                            if (oGuiaTransportista.lDocRel != null && oGuiaTransportista.lDocRel.Count > 0)
                            {
                                foreach (GuiaRemisionDocumentoRelacionado item in oGuiaTransportista.lDocRel)
                                {
                                    item.serie = oGuiaTransportista.eTransportista.serie;
                                    item.numero = int.Parse(Numero);
                                    status = new daGuiaTransportistaDocumentoRelacionadoV2().Guardar(connApi, oGuiaTransportista.eTransportista.rucEmisor, item);
                                    if (!status) scope.Dispose();
                                }
                            }
                        }

                        //Ingreso de Conductores
                        if (status)
                        {
                            if (oGuiaTransportista.lConductor != null && oGuiaTransportista.lConductor.Count > 0)
                            {
                                foreach (GuiaRemisionConductor item in oGuiaTransportista.lConductor)
                                {
                                    item.rucEmisor = oGuiaTransportista.eTransportista.rucEmisor;
                                    item.serie = oGuiaTransportista.eTransportista.serie;
                                    item.numero = int.Parse(Numero);
                                    //item.IdGuiaRemision = IdGuiaRemision;
                                    status = new daGuiaTransportistaConductorV2().Guardar(connApi, item);
                                    if (!status) scope.Dispose();
                                }
                            }
                        }

                        //Ingreso de Vehículos
                        if (status)
                        {
                            if (oGuiaTransportista.lVehiculo != null && oGuiaTransportista.lVehiculo.Count > 0)
                            {
                                foreach (GuiaRemisionVehiculo item in oGuiaTransportista.lVehiculo)
                                {
                                    item.rucEmisor = oGuiaTransportista.eTransportista.rucEmisor;
                                    item.serie = oGuiaTransportista.eTransportista.serie;
                                    item.numero = int.Parse(Numero);
                                    //item.IdGuiaRemision = IdGuiaRemision;
                                    status = new daGuiaTransportistaVehiculoV2().Guardar(connApi, item);
                                    if (!status) scope.Dispose();
                                }
                            }
                        }
                        ////TRANSPORTISTA PAGO

                        //Ingreso de Items
                        if (status)
                        {
                            if (oGuiaTransportista.lDetalleBien != null)
                            {
                                foreach (GuiaTrasportistaDetalle item in oGuiaTransportista.lDetalleBien)
                                {
                                    item.IdEmisor = oGuiaTransportista.eTransportista.rucEmisor;
                                    item.Serie = oGuiaTransportista.eTransportista.serie;
                                    item.Numero = int.Parse(Numero);
                                    //item.IdGuiaRemision = IdGuiaRemision;
                                    status = new daGuiaTransportistaDetalleV2().Guardar(connApi, item);
                                    if (!status) scope.Dispose();
                                }
                            }
                        }

                        if (status)
                        {
                            //Ingreso de Campos Adicionales
                            if (oGuiaTransportista.lCampoAdicional != null)
                            {
                                foreach (EmisorCampoAdicionalRegistro item in oGuiaTransportista.lCampoAdicional)
                                {
                                    item.idEmisor = oGuiaTransportista.eTransportista.rucEmisor;
                                    item.serie = oGuiaTransportista.eTransportista.serie;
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
                oGuiaTransportista.eTransportista.numero = int.Parse(Numero);

                /*F_emision*/
                //string dateString = Convert.ToString(oGuiaRemision.fechaEmision);
                //string fecha1 = DateTime.ParseExact(oGuiaRemision.fechaEmision, "dd/MM/yyyy HH:mm:ss", null).ToString("dd/MM/yyyy");
                string fecha1 = oGuiaTransportista.eTransportista.fechaEmision.Substring(0, 10);
                DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));

                var nombre = $"{oGuiaTransportista.eTransportista.rucEmisor}-{oGuiaTransportista.eTransportista.tipoDocEmision}-{oGuiaTransportista.eTransportista.serie}-{oGuiaTransportista.eTransportista.numero}";
                var ruta = $"PE/{oGuiaTransportista.eTransportista.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oGuiaTransportista.eTransportista.tipoDocEmision}/{nombre}";

                System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                _ = EnviarCola($"{ruta}/{nombre}.json", oGuiaTransportista.eTransportista.tipoDocEmision);

            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("brGuiaTransportista-Guardar", ex);
            }
            finally
            {
                if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
            }

            return status;
        }
    }
}
