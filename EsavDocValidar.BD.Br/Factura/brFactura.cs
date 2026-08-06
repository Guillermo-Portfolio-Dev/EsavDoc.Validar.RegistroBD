using EsavDoc.Validar.BD.Be.Commons;
using EsavDoc.Validar.BD.Be.Factura;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.Commons;
using EsavDocValidar.BD.Da.Factura;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;

namespace EsavDocValidar.BD.Br.Factura
{
    public class brFactura : brGenerico
    {
        public bool Guardar_(beFacturaObj oFactura)
        {
            bool status = false;
            string Numero = "";
            SqlTransaction transaction = null;

            try
            {
                connApi.Open();
                transaction = connApi.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

                try
                {
                    status = new daFactura().Guardar(connApi, transaction, oFactura.eCabecera);
                    Numero = oFactura.eCabecera.numero.ToString();

                    if (status && oFactura.eCabecera.FacturaAnticipada != null &&
                        oFactura.eCabecera.FacturaAnticipada.Count() > 0)
                    {
                        string _Nro = int.Parse(Numero).ToString();
                        foreach (var item in oFactura.eCabecera.FacturaAnticipada)
                        {
                            item.rucEmisor = oFactura.eCabecera.rucEmisor;
                            item.serie = oFactura.eCabecera.serie;
                            item.numero = _Nro;
                            status = new daFacturaAnticipada().Guardar(connApi, transaction, item);

                            if (status && !item.externo)
                            {
                                status = new daFacturaAnticipada().ActualizarMontoFacturaAnticipo(
                                    connApi, transaction, item.montoAnticipado,
                                    oFactura.eCabecera.rucEmisor,
                                    oFactura.eCabecera.tipoDocEmision,
                                    item.identificadorPago.Split('-')[0],
                                    Int32.Parse(item.identificadorPago.Split('-')[1]));
                            }

                            if (!status) break;
                        }
                    }

                    if (status && oFactura.eCabecera.FormaPago != null)
                    {
                        if (oFactura.eCabecera.FormaPago == "Contado" ||
                            oFactura.eCabecera.FormaPago == "Credito")
                        {
                            string _Nro = int.Parse(Numero).ToString();
                            beFacturaFormaPago oFormaPago = new beFacturaFormaPago
                            {
                                accion = 1,
                                IdEmisor = oFactura.eCabecera.rucEmisor,
                                serie = oFactura.eCabecera.serie,
                                numero = _Nro,
                                FormaPago = oFactura.eCabecera.FormaPago,
                                MontoPendientePago = oFactura.eCabecera.MontoPendientePago,
                                FechaPago = oFactura.eCabecera.FechaPago,
                                PagoCuotas = (oFactura.eCabecera.Cuotas?.Count() > 0)
                            };

                            status = new daFacturaFormaPago().Guardar(connApi, transaction, oFormaPago);

                            if (status && oFactura.eCabecera.Cuotas?.Count() > 0)
                            {
                                foreach (var item in oFactura.eCabecera.Cuotas)
                                {
                                    item.accion = 1;
                                    item.IdEmisor = oFactura.eCabecera.rucEmisor;
                                    item.serie = oFactura.eCabecera.serie;
                                    item.numero = _Nro;
                                    status = new daFacturaFormaPagoCuota().Guardar(connApi, transaction, item);

                                    if (status)
                                    {
                                        string fechaCuota = item.FechaPagoCuota.Substring(0, 10);
                                        DateTime fc = DateTime.Parse(fechaCuota, CultureInfo.GetCultureInfo("es-ES"));
                                        item.FechaPagoCuota = fc.ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        break;
                                    }
                                }
                            }
                        }
                    }

                    // Documentos de Despacho
                    if (status && oFactura.lDocDespacho != null)
                    {
                        foreach (beFacturaDocumentoDespacho item in oFactura.lDocDespacho)
                        {
                            item.IdEmisor = oFactura.eCabecera.rucEmisor;
                            item.serie = oFactura.eCabecera.serie;
                            item.numero = int.Parse(Numero).ToString();
                            status = new daFacturaDocumentoDespacho().Guardar(connApi, transaction, item);
                            if (!status) break;
                        }
                    }

                    // Documentos Adicionales
                    if (status && oFactura.lDocAdicional != null)
                    {
                        foreach (beFacturaDocumentoAdicional item in oFactura.lDocAdicional)
                        {
                            item.IdEmisor = oFactura.eCabecera.rucEmisor;
                            item.serie = oFactura.eCabecera.serie;
                            item.numero = int.Parse(Numero).ToString();
                            status = new daFacturaDocumentoAdicional().Guardar(connApi, transaction, item);
                            if (!status) break;
                        }
                    }

                    // Orden de Compra
                    if (status && oFactura.lOrdenCompra != null)
                    {
                        foreach (beFacturaOrdenCompra item in oFactura.lOrdenCompra)
                        {
                            item.IdEmisor = oFactura.eCabecera.rucEmisor;
                            item.serie = oFactura.eCabecera.serie;
                            item.numero = int.Parse(Numero).ToString();
                            status = new daFacturaOrdenCompra().Guardar(connApi, transaction, item);
                            if (!status) break;
                        }
                    }

                    // Ingreso de Items (Detalle)
                    if (status && oFactura.lDetalle != null)
                    {
                        foreach (beFacturaDetalle item in oFactura.lDetalle)
                        {
                            item.IdEmisor = oFactura.eCabecera.rucEmisor;
                            item.serie = oFactura.eCabecera.serie;
                            item.numero = int.Parse(Numero).ToString();
                            item.listaPropiedad = item.listaPropiedad ?? new List<beFacturaDeliveryDetalle>();
                            item.Item_CommodityClassification_ItemClassificationCode = item.codigoSunat;

                            status = new daFacturaDetalle().Guardar(connApi, transaction, item);
                            if (status && oFactura.eCabecera.idTipoFactura != "0202" &&
                                oFactura.eCabecera.idTipoFactura != "0205")
                            {
                                foreach (var campoAdicional in item.listaPropiedad)
                                {
                                    status = new daCampoAdicionalDetalleRegistro().Guardar_01(
                                        connApi, transaction, campoAdicional,
                                        1, item.IdEmisor,
                                        int.Parse(oFactura.eCabecera.rubroEmisor),
                                        oFactura.eCabecera.tipoDocEmision,
                                        item.serie, item.numero);
                                    if (!status) break;
                                }
                            }

                            if (status)
                            {
                                // Detalle Total
                                List<beFacturaDetalleTotal> lFacturaDetalleTotalTemp =
                                    oFactura.lDetalleTotal.Where(x => x.Index == item.index).ToList();

                                foreach (beFacturaDetalleTotal itemDetalleTotal in lFacturaDetalleTotalTemp)
                                {
                                    itemDetalleTotal.IdEmisor = oFactura.eCabecera.rucEmisor;
                                    itemDetalleTotal.Serie = oFactura.eCabecera.serie;
                                    itemDetalleTotal.Numero = int.Parse(Numero).ToString();
                                    itemDetalleTotal.Amount_CurrencyID = oFactura.eCabecera.tipoMoneda;

                                    status = new daFacturaDetalleTotal().Guardar(connApi, transaction, itemDetalleTotal);
                                    if (!status) break;
                                }

                                // Transporte Carga
                                if (status && item.TransporteCarga != null)
                                {
                                    item.TransporteCarga.IdEmisor = item.IdEmisor;
                                    item.TransporteCarga.Serie = item.serie;
                                    item.TransporteCarga.Numero = item.numero;
                                    item.TransporteCarga.indexDTC = item.index;
                                    status = new daFacturaDetalleTransporteCarga().Guardar(connApi, transaction, item.TransporteCarga);
                                }

                                // Delivery Detalle
                                if (status && item.listaPropiedad != null &&
                                    (oFactura.eCabecera.idTipoFactura == "0202" ||
                                     oFactura.eCabecera.idTipoFactura == "0205"))
                                {
                                    foreach (beFacturaDeliveryDetalle itemDelivery in item.listaPropiedad)
                                    {
                                        itemDelivery.Accion = 1;
                                        itemDelivery.IdEmisor = item.IdEmisor;
                                        itemDelivery.Serie = item.serie;
                                        itemDelivery.Numero = item.numero;
                                        itemDelivery.IdDetalle = item.index;
                                        status = new daFacturaDeliveryDetalle().Guardar(connApi, transaction, itemDelivery);
                                        if (!status) break;
                                    }
                                }
                            }

                            if (!status) break;
                        }
                    }

                    // Total
                    if (status && oFactura.eTotal != null)
                    {
                        oFactura.eTotal.IdEmisor = oFactura.eCabecera.rucEmisor;
                        oFactura.eTotal.serie = oFactura.eCabecera.serie;
                        oFactura.eTotal.numero = int.Parse(Numero).ToString();
                        status = new daFacturaTotal().Guardar(connApi, transaction, oFactura.eTotal);
                    }

                    // Globales
                    if (status && oFactura.lGlobales != null)
                    {
                        foreach (beFacturaGlobal item in oFactura.lGlobales)
                        {
                            item.IdEmisor = oFactura.eCabecera.rucEmisor;
                            item.Serie = oFactura.eCabecera.serie;
                            item.Numero = int.Parse(Numero).ToString();
                            status = new daFacturaGlobal().Guardar(connApi, transaction, item);
                            if (!status) break;
                        }
                    }

                    // Campos Adicionales
                    if (status && oFactura.lCampoAdicional != null)
                    {
                        foreach (beEmisorCampoAdicionalRegistro item in oFactura.lCampoAdicional)
                        {
                            item.IdEmisor = oFactura.eCabecera.rucEmisor;
                            item.Serie = oFactura.eCabecera.serie;
                            item.Numero = int.Parse(Numero);
                            status = new daEmisorCampoAdicionalRegistro().Guardar_(connApi, transaction, item);
                            if (!status) break;
                        }
                    }

                    if (status)
                    {
                        transaction.Commit();
                    }
                    else
                    {
                        transaction.Rollback();
                    }
                }
                catch (Exception)
                {
                    transaction?.Rollback();
                    throw;
                }

                if (status)
                {
                    oFactura.eCabecera.numero = int.Parse(Numero);
                    string fecha1 = oFactura.eCabecera.fechaEmision.Substring(0, 10);
                    DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));

                    var nombre = $"{oFactura.eCabecera.rucEmisor}-{oFactura.eCabecera.tipoDocEmision}-{oFactura.eCabecera.serie}-{oFactura.eCabecera.numero}";
                    var ruta = $"PE/{oFactura.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oFactura.eCabecera.tipoDocEmision}/{nombre}";
                    _ = EnviarCola($"{ruta}/{nombre}.json", oFactura.eCabecera.tipoDocEmision);
                }

                return status;
            }
            catch (Exception ex)
            {
                status = false;
                string mensaje = ex.ToString();

                if (mensaje.Contains("Execution Timeout Expired") ||
                    mensaje.Contains("Operation cancelled by user") ||
                    mensaje.Contains("deadlocked"))
                {
                    string fecha1 = oFactura.eCabecera.fechaEmision.Substring(0, 10);
                    DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
                    var nombre = $"{oFactura.eCabecera.rucEmisor}-{oFactura.eCabecera.tipoDocEmision}-{oFactura.eCabecera.serie}-{oFactura.eCabecera.numero}";
                    var ruta = $"PE/{oFactura.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oFactura.eCabecera.tipoDocEmision}/{nombre}";

                    _ = NoRegistradoenBD($"{oFactura.eCabecera.rucEmisor}-{oFactura.eCabecera.serie}-{oFactura.eCabecera.numero}");
                    _ = ReenvioColaBD($"{ruta}/{nombre}.json", oFactura.eCabecera.tipoDocEmision);
                }

                _ = LogAsync("GuardarFactura", ex);
            }
            finally
            {
                // Asegurar que la conexión se cierre
                if (connApi != null && connApi.State == ConnectionState.Open)
                {
                    connApi.Close();
                    connApi.Dispose();
                }
            }

            return status;
        }
    }
}
