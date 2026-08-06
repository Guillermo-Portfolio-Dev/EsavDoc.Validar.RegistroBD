using EsavDoc.Validar.BD.Be.Commons;
using EsavDoc.Validar.BD.Be.NotaCredito;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.Commons;
using EsavDocValidar.BD.Da.NotaCredito;
using System;
using System.Globalization;
using System.Linq;
using System.Transactions;

namespace EsavDocValidar.BD.Br.NotaCredito
{
    public class brNotaCredito : brGenerico
    {
        public bool Guardar(beNotaCreditoObj oNotaCredito)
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
                        //oNotaCredito.TipoCambio = oNotaCredito.Tipocambio;
                        oNotaCredito.eCabecera.tipoCambio = oNotaCredito.eCabecera.TipoCambio;
                        status = new daNotaCredito().Guardar(connApi, oNotaCredito.eCabecera, out Numero);

                        if (status)
                        {
                            if (oNotaCredito.lDetalle != null)
                            {
                                foreach (beNotaCreditoDetalle item in oNotaCredito.lDetalle)
                                {
                                    item.IdEmisor = oNotaCredito.eCabecera.rucEmisor;
                                    item.serie = oNotaCredito.eCabecera.serie;
                                    item.numero = oNotaCredito.eCabecera.numero.ToString();
                                    //item.IdNotaCredito = IdNotaCredito;
                                    status = new daNotaCreditoDetalle().Guardar(connApi, item);
                                    if (!status) break;
                                }
                            }
                        }
                        if (status)
                        {
                            if (oNotaCredito.eCabecera.FormaPago != null)
                            {
                                #region FormaPago[]
                                //foreach (var FP in oNotaCredito.FormaPago)
                                //{
                                //    if (FP.tipoSunat == "Credito")
                                //    {

                                //        string _Nro = int.Parse(Numero).ToString();
                                //        beNotaCreditoFormaPago oFormaPago = new beNotaCreditoFormaPago();
                                //        oFormaPago.accion = 1;
                                //        oFormaPago.IdEmisor = oNotaCredito.rucEmisor;
                                //        oFormaPago.serie = oNotaCredito.serie;
                                //        oFormaPago.numero = _Nro;
                                //        oFormaPago.FormaPago = FP.tipoSunat;
                                //        oFormaPago.MontoPendientePago = oNotaCredito.MontoPendientePago;
                                //        oFormaPago.FechaPago = oNotaCredito.FechaPago;
                                //        oFormaPago.PagoCuotas = (oNotaCredito.Cuotas != null ? (oNotaCredito.Cuotas.Count() > 0 ? true : false) : false);
                                //        status = new daNotaCreditoFormaPago().Guardar(connApi, oFormaPago);
                                //        if (oNotaCredito.Cuotas != null)
                                //        {
                                //            if (oNotaCredito.Cuotas.Count() > 0)
                                //            {
                                //                oNotaCredito.Cuotas.ForEach(item =>
                                //                {
                                //                    item.accion = 1;
                                //                    item.IdEmisor = oNotaCredito.rucEmisor;
                                //                    item.serie = oNotaCredito.serie;
                                //                    item.numero = _Nro;
                                //                    status = new daNotaCreditoFormaPagoCuota().Guardar(connApi, item);

                                //                    /*F_emision*/
                                //                    string fechaCuota = item.FechaPagoCuota.Substring(0, 10);
                                //                    DateTime fc = DateTime.Parse(fechaCuota, CultureInfo.GetCultureInfo("es-ES"));
                                //                    item.FechaPagoCuota = fc.ToString("dd/MM/yyyy");
                                //                });
                                //            }
                                //        }

                                //    }
                                //}
                                #endregion
                                if (oNotaCredito.eCabecera.FormaPago == "Credito")
                                {

                                    beNotaCreditoFormaPago oFormaPago = new beNotaCreditoFormaPago();
                                    oFormaPago.accion = 1;
                                    oFormaPago.IdEmisor = oNotaCredito.eCabecera.rucEmisor;
                                    oFormaPago.serie = oNotaCredito.eCabecera.serie;
                                    oFormaPago.numero = oNotaCredito.eCabecera.numero.ToString();
                                    oFormaPago.FormaPago = oNotaCredito.eCabecera.FormaPago;
                                    oFormaPago.MontoPendientePago = oNotaCredito.eCabecera.MontoPendientePago;
                                    oFormaPago.FechaPago = oNotaCredito.eCabecera.FechaPago;
                                    oFormaPago.PagoCuotas = (oNotaCredito.eCabecera.Cuotas != null ? (oNotaCredito.eCabecera.Cuotas.Count() > 0 ? true : false) : false);
                                    status = new daNotaCreditoFormaPago().Guardar(connApi, oFormaPago);
                                    if (oNotaCredito.eCabecera.Cuotas != null)
                                    {
                                        if (oNotaCredito.eCabecera.Cuotas.Count() > 0)
                                        {
                                            oNotaCredito.eCabecera.Cuotas.ForEach(item =>
                                            {
                                                item.accion = 1;
                                                item.IdEmisor = oNotaCredito.eCabecera.rucEmisor;
                                                item.serie = oNotaCredito.eCabecera.serie;
                                                item.numero = oNotaCredito.eCabecera.numero.ToString();
                                                status = new daNotaCreditoFormaPagoCuota().Guardar(connApi, item);

                                                /*F_emision*/
                                                string fechaCuota = item.FechaPagoCuota.Substring(0, 10);
                                                DateTime fc = DateTime.Parse(fechaCuota, CultureInfo.GetCultureInfo("es-ES"));
                                                item.FechaPagoCuota = fc.ToString("dd/MM/yyyy");
                                            });
                                        }
                                    }

                                }
                            }
                        }
                        if (status)
                        {
                            //Ingreso de Impuestos
                            if (oNotaCredito.eTotal != null)
                            {
                                oNotaCredito.eTotal.IdEmisor = oNotaCredito.eCabecera.rucEmisor;
                                oNotaCredito.eTotal.serie = oNotaCredito.eCabecera.serie;
                                oNotaCredito.eTotal.numero = oNotaCredito.eCabecera.numero.ToString();
                                oNotaCredito.eTotal.codigotGratuita = oNotaCredito.eTotal.tGratuita > 0 ? oNotaCredito.eTotal.Ca05_TaxAmount_TaxSubTotal : null;
                                status = new daNotaCreditoImpuesto().Guardar(connApi, oNotaCredito.eTotal);
                            }
                        }
                        if (status)
                        {
                            if (oNotaCredito.lGlobales != null)
                            {
                                foreach (beNotaCreditoGlobal item in oNotaCredito.lGlobales)
                                {
                                    item.IdEmisor = oNotaCredito.eCabecera.rucEmisor;
                                    item.Serie = oNotaCredito.eCabecera.serie;
                                    item.Numero = oNotaCredito.eCabecera.numero.ToString();
                                    status = new daNotaCreditoGlobal().Guardar(connApi, item);

                                    if (!status)
                                    {
                                        scope.Dispose();
                                        break;
                                    }
                                }
                            }
                        }
                        if (status)
                        {
                            //Ingreso de Campos Adicionales
                            if (oNotaCredito.lCampoAdicional != null)
                            {
                                foreach (beEmisorCampoAdicionalRegistro item in oNotaCredito.lCampoAdicional)
                                {
                                    item.IdEmisor = oNotaCredito.eCabecera.rucEmisor;
                                    item.Serie = oNotaCredito.eCabecera.serie;
                                    item.Numero = oNotaCredito.eCabecera.numero;
                                    status = new daEmisorCampoAdicionalRegistro().Guardar(connApi, item);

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

                string fecha1 = oNotaCredito.eCabecera.fechaEmision.Substring(0, 10);
                var dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-PE"));

                var nombre = $"{oNotaCredito.eCabecera.rucEmisor}-{oNotaCredito.eCabecera.tipoDocEmision}-{oNotaCredito.eCabecera.serie}-{oNotaCredito.eCabecera.numero}";
                var ruta = $"PE/{oNotaCredito.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oNotaCredito.eCabecera.tipoDocEmision}/{nombre}";

                System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                _ = EnviarCola($"{ruta}/{nombre}.json", oNotaCredito.eCabecera.tipoDocEmision);
            }
            catch (Exception ex)
            {
                status = false;
                string mensaje = ex.ToString();

                if (mensaje.Contains("Execution Timeout Expired") || mensaje.Contains("Operation cancelled by user"))
                {
                    string fecha1 = oNotaCredito.eCabecera.fechaEmision.Substring(0, 10);
                    DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
                    var nombre = $"{oNotaCredito.eCabecera.rucEmisor}-{oNotaCredito.eCabecera.tipoDocEmision}-{oNotaCredito.eCabecera.serie}-{oNotaCredito.eCabecera.numero}";
                    var ruta = $"PE/{oNotaCredito.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oNotaCredito.eCabecera.tipoDocEmision}/{nombre}";
                    _ = NoRegistradoenBD($"{oNotaCredito.eCabecera.rucEmisor}-{oNotaCredito.eCabecera.serie}-{oNotaCredito.eCabecera.numero}");

                    _ = ReenvioColaBD($"{ruta}/{nombre}.json", oNotaCredito.eCabecera.tipoDocEmision);
                }
                _ = LogAsync("brNotaCredito-Guardar", ex);
            }
            finally
            {
                if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
            }
            return status;
        }
    }
}
