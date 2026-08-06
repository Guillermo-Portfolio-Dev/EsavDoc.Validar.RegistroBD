using EsavDoc.Validar.BD.Be.Boleta;
using EsavDoc.Validar.BD.Be.Commons;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.Boleta;
using EsavDocValidar.BD.Da.Commons;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace EsavDocValidar.BD.Br.Boleta
{
    public class brBoleta : brGenerico
    {
        //public bool Guardar(beBoletaObj oBoleta)
        //{
        //    bool status = false;
        //    string Numero = "";

        //    try
        //    {
        //        using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required,
        //            new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted, Timeout = TimeSpan.FromMinutes(3) },
        //            TransactionScopeAsyncFlowOption.Enabled))
        //        {
        //            using (connApi)
        //            {
        //                connApi.Open();
        //                status = new daBoleta().Guardar(connApi, oBoleta.eCabecera);
        //                Numero = oBoleta.eCabecera.numero.ToString();
        //                if (status)
        //                {
        //                    if (oBoleta.eCabecera.BoletaAnticipada != null && oBoleta.eCabecera.BoletaAnticipada.Count > 0)
        //                    {
        //                        string _Nro = int.Parse(Numero).ToString();
        //                        foreach (var item in oBoleta.eCabecera.BoletaAnticipada)
        //                        {
        //                            item.rucEmisor = oBoleta.eCabecera.rucEmisor;
        //                            item.serie = oBoleta.eCabecera.serie;
        //                            item.numero = _Nro;
        //                            status = new daBoletaAnticipada().Guardar(connApi, item);

        //                            if (!item.externo)
        //                            {
        //                                status = new daBoletaAnticipada().ActualizarMontoBoletaAnticipo(connApi, item.montoAnticipado, oBoleta.eCabecera.rucEmisor, oBoleta.eCabecera.tipoDocEmision, item.identificadorPago.Split('-')[0], int.Parse(item.identificadorPago.Split('-')[1]));
        //                            }

        //                            if (!status) break;
        //                        }
        //                    }
        //                }

        //                if (status && oBoleta.lDocDespacho.Count > 0)
        //                {
        //                    foreach (beBoletaDocumentoDespacho item in oBoleta.lDocDespacho)
        //                    {
        //                        item.IdEmisor = oBoleta.eCabecera.rucEmisor;
        //                        item.serie = oBoleta.eCabecera.serie;
        //                        item.numero = int.Parse(Numero).ToString();
        //                        status = new daBoletaDocumentoDespacho().Guardar(connApi, item);
        //                        if (!status) break;
        //                    }
        //                }

        //                if (status && oBoleta.lDocAdicional != null)
        //                {
        //                    foreach (beBoletaDocumentoAdicional item in oBoleta.lDocAdicional)
        //                    {
        //                        item.IdEmisor = oBoleta.eCabecera.rucEmisor;
        //                        item.serie = oBoleta.eCabecera.serie;
        //                        item.numero = int.Parse(Numero).ToString();
        //                        status = new daBoletaDocumentoAdicional().Guardar(connApi, item);
        //                        if (!status) break;
        //                    }
        //                }

        //                if (status && oBoleta.lOrdenCompra != null)
        //                {
        //                    foreach (beBoletaOrdenCompra item in oBoleta.lOrdenCompra)
        //                    {
        //                        item.IdEmisor = oBoleta.eCabecera.rucEmisor;
        //                        item.serie = oBoleta.eCabecera.serie;
        //                        item.numero = int.Parse(Numero).ToString();
        //                        status = new daBoletaOrdenCompra().Guardar(connApi, item);
        //                        if (!status) break;
        //                    }
        //                }

        //                if (status && oBoleta.lDetalle != null)
        //                {
        //                    foreach (beBoletaDetalle item in oBoleta.lDetalle)
        //                    {
        //                        item.IdEmisor = oBoleta.eCabecera.rucEmisor;
        //                        item.serie = oBoleta.eCabecera.serie;
        //                        item.numero = int.Parse(Numero).ToString();
        //                        item.listaPropiedad = item.listaPropiedad ?? new List<beBoletaDeliveryDetalle>();
        //                        item.codigoSunat = item.codigoSunat;

        //                        status = new daBoletaDetalle().Guardar(connApi, item);
        //                        if (!status) break;

        //                        foreach (var campoAdicional in item.listaPropiedad)
        //                        {
        //                            campoAdicional.IdDetalle = item.index;
        //                            status = new daCampoAdicionalDetalleRegistro().Guardar_03(connApi, campoAdicional, 1, item.IdEmisor, int.Parse(oBoleta.eCabecera.rubroEmisor), oBoleta.eCabecera.tipoDocEmision, item.serie, item.numero
        //                            );
        //                            if (!status) break;
        //                        }

        //                        if (status)
        //                        {
        //                            var lBoletaDetalleTotalTemp = oBoleta.lDetalleTotal.Where(x => x.Index == item.index).ToList();
        //                            foreach (beBoletaDetalleTotal itemDetalleTotal in lBoletaDetalleTotalTemp)
        //                            {
        //                                itemDetalleTotal.IdEmisor = oBoleta.eCabecera.rucEmisor;
        //                                itemDetalleTotal.Serie = oBoleta.eCabecera.serie;
        //                                itemDetalleTotal.Numero = int.Parse(Numero).ToString();
        //                                itemDetalleTotal.Amount_CurrencyID = oBoleta.eCabecera.tipoMoneda;

        //                                status = new daBoletaDetalleTotal().Guardar(connApi, itemDetalleTotal);
        //                                if (!status)
        //                                {
        //                                    scope.Dispose();
        //                                    break;
        //                                }
        //                            }

        //                            if (status && item.listaPropiedad != null && (oBoleta.eCabecera.idTipoBoleta == "0202" || oBoleta.eCabecera.idTipoBoleta == "0205"))
        //                            {
        //                                foreach (beBoletaDeliveryDetalle itemDelivery in item.listaPropiedad)
        //                                {
        //                                    itemDelivery.IdEmisor = item.IdEmisor;
        //                                    itemDelivery.Serie = item.serie;
        //                                    itemDelivery.Numero = item.numero;
        //                                    itemDelivery.IdDetalle = item.index;
        //                                    status = new daBoletaDeliveryDetalle().Guardar(connApi, itemDelivery);
        //                                    if (!status)
        //                                    {
        //                                        scope.Dispose();
        //                                        break;
        //                                    }
        //                                }
        //                            }
        //                        }
        //                        else
        //                        {
        //                            scope.Dispose();
        //                            break;
        //                        }
        //                    }
        //                }

        //                if (status && oBoleta.eTotal != null)
        //                {
        //                    oBoleta.eTotal.IdEmisor = oBoleta.eCabecera.rucEmisor;
        //                    oBoleta.eTotal.serie = oBoleta.eCabecera.serie;
        //                    oBoleta.eTotal.numero = int.Parse(Numero).ToString();
        //                    status = new daBoletaTotal().Guardar(connApi, oBoleta.eTotal);
        //                }

        //                if (status && oBoleta.lGlobales != null)
        //                {
        //                    foreach (beBoletaGlobal item in oBoleta.lGlobales)
        //                    {
        //                        item.IdEmisor = oBoleta.eCabecera.rucEmisor;
        //                        item.Serie = oBoleta.eCabecera.serie;
        //                        item.Numero = int.Parse(Numero).ToString();
        //                        status = new daBoletaGlobal().Guardar(connApi, item);
        //                        if (!status) break;
        //                    }
        //                }

        //                if (status && oBoleta.lCampoAdicional != null)
        //                {
        //                    foreach (beEmisorCampoAdicionalRegistro item in oBoleta.lCampoAdicional)
        //                    {
        //                        item.IdEmisor = oBoleta.eCabecera.rucEmisor;
        //                        item.Serie = oBoleta.eCabecera.serie;
        //                        item.Numero = int.Parse(Numero);
        //                        status = new daEmisorCampoAdicionalRegistro().Guardar(connApi, item);
        //                        if (!status) break;
        //                    }
        //                }
        //            }

        //            if (status)
        //            {
        //                scope.Complete();
        //            }

        //            oBoleta.eCabecera.numero = int.Parse(Numero);
        //            //oBoleta.eCabecera.fechaEmision = DateTime.ParseExact(oBoleta.eCabecera.fechaEmision, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture).ToString("dd-MM-yyyy");
        //            //oBoleta.eCabecera.fechaVencimiento = DateTime.ParseExact(oBoleta.eCabecera.fechaVencimiento, "dd/MM/yyyy", CultureInfo.InvariantCulture).ToString("dd-MM-yyyy");
        //            string fecha1 = oBoleta.eCabecera.fechaEmision.Substring(0, 10);
        //            DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
        //            //oBoleta.eCabecera.fechaEmision = dt1.ToString("dd/MM/yyyy");
        //            ///*F_vencimiento*/
        //            //string fecha2 = oBoleta.eCabecera.fechaVencimiento.Substring(0, 10);
        //            //DateTime dt2 = DateTime.Parse(fecha2, CultureInfo.GetCultureInfo("es-ES"));
        //            //oBoleta.eCabecera.fechaVencimiento = dt2.ToString("dd/MM/yyyy");


        //            var nombre = $"{oBoleta.eCabecera.rucEmisor}-{oBoleta.eCabecera.tipoDocEmision}-{oBoleta.eCabecera.serie}-{oBoleta.eCabecera.numero}";
        //            var ruta = $"PE/{oBoleta.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oBoleta.eCabecera.tipoDocEmision}/{nombre}";

        //            //System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
        //            //_ = await SubirJson(ruta, $"{nombre}.json", new MemoryStream(Ansi1252.GetBytes(new JavaScriptSerializer().Serialize(oBoleta))));
        //            _ = EnviarCola($"{ruta}/{nombre}.json", oBoleta.eCabecera.tipoDocEmision);

        //            return true;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        status = false;
        //        string mensaje = ex.ToString();

        //        if (mensaje.Contains("Execution Timeout Expired") || mensaje.Contains("Operation cancelled by user"))
        //        {
        //            string fecha1 = oBoleta.eCabecera.fechaEmision.Substring(0, 10);
        //            DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
        //            var nombre = $"{oBoleta.eCabecera.rucEmisor}-{oBoleta.eCabecera.tipoDocEmision}-{oBoleta.eCabecera.serie}-{oBoleta.eCabecera.numero}";
        //            var ruta = $"PE/{oBoleta.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oBoleta.eCabecera.tipoDocEmision}/{nombre}";
        //            _ = NoRegistradoenBD($"{oBoleta.eCabecera.rucEmisor}-{oBoleta.eCabecera.serie}-{oBoleta.eCabecera.numero}");

        //            _ = ReenvioColaBD($"{ruta}/{nombre}.json", oBoleta.eCabecera.tipoDocEmision);
        //        }
        //        _ = LogAsync("GuardarBoleta", ex);
        //    }

        //    return status;
        //}
        public bool Guardar_(beBoletaObj oBoleta)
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
                    status = new daBoleta().Guardar(connApi, transaction, oBoleta.eCabecera);
                    Numero = oBoleta.eCabecera.numero.ToString();
                    if (status)
                    {
                        if (oBoleta.eCabecera.BoletaAnticipada != null && oBoleta.eCabecera.BoletaAnticipada.Count > 0)
                        {
                            string _Nro = int.Parse(Numero).ToString();
                            foreach (var item in oBoleta.eCabecera.BoletaAnticipada)
                            {
                                item.rucEmisor = oBoleta.eCabecera.rucEmisor;
                                item.serie = oBoleta.eCabecera.serie;
                                item.numero = _Nro;
                                status = new daBoletaAnticipada().Guardar(connApi, transaction, item);

                                if (!item.externo)
                                {
                                    status = new daBoletaAnticipada().ActualizarMontoBoletaAnticipo(connApi, transaction, item.montoAnticipado, oBoleta.eCabecera.rucEmisor, oBoleta.eCabecera.tipoDocEmision, item.identificadorPago.Split('-')[0], int.Parse(item.identificadorPago.Split('-')[1]));
                                }

                                if (!status) break;
                            }
                        }
                    }

                    if (status && oBoleta.lDocDespacho.Count > 0)
                    {
                        foreach (beBoletaDocumentoDespacho item in oBoleta.lDocDespacho)
                        {
                            item.IdEmisor = oBoleta.eCabecera.rucEmisor;
                            item.serie = oBoleta.eCabecera.serie;
                            item.numero = int.Parse(Numero).ToString();
                            status = new daBoletaDocumentoDespacho().Guardar(connApi, transaction, item);
                            if (!status) break;
                        }
                    }

                    if (status && oBoleta.lDocAdicional != null)
                    {
                        foreach (beBoletaDocumentoAdicional item in oBoleta.lDocAdicional)
                        {
                            item.IdEmisor = oBoleta.eCabecera.rucEmisor;
                            item.serie = oBoleta.eCabecera.serie;
                            item.numero = int.Parse(Numero).ToString();
                            status = new daBoletaDocumentoAdicional().Guardar(connApi, transaction, item);
                            if (!status) break;
                        }
                    }

                    if (status && oBoleta.lOrdenCompra != null)
                    {
                        foreach (beBoletaOrdenCompra item in oBoleta.lOrdenCompra)
                        {
                            item.IdEmisor = oBoleta.eCabecera.rucEmisor;
                            item.serie = oBoleta.eCabecera.serie;
                            item.numero = int.Parse(Numero).ToString();
                            status = new daBoletaOrdenCompra().Guardar(connApi, transaction, item);
                            if (!status) break;
                        }
                    }

                    if (status && oBoleta.lDetalle != null)
                    {
                        foreach (beBoletaDetalle item in oBoleta.lDetalle)
                        {
                            item.IdEmisor = oBoleta.eCabecera.rucEmisor;
                            item.serie = oBoleta.eCabecera.serie;
                            item.numero = int.Parse(Numero).ToString();
                            item.listaPropiedad = item.listaPropiedad ?? new List<beBoletaDeliveryDetalle>();
                            item.codigoSunat = item.codigoSunat;

                            status = new daBoletaDetalle().Guardar(connApi, transaction, item);
                            if (!status) break;

                            foreach (var campoAdicional in item.listaPropiedad)
                            {
                                campoAdicional.IdDetalle = item.index;
                                status = new daCampoAdicionalDetalleRegistro().Guardar_03(connApi, transaction, campoAdicional, 1, item.IdEmisor, int.Parse(oBoleta.eCabecera.rubroEmisor), oBoleta.eCabecera.tipoDocEmision, item.serie, item.numero
                                );
                                if (!status) break;
                            }

                            if (status)
                            {
                                var lBoletaDetalleTotalTemp = oBoleta.lDetalleTotal.Where(x => x.Index == item.index).ToList();
                                foreach (beBoletaDetalleTotal itemDetalleTotal in lBoletaDetalleTotalTemp)
                                {
                                    itemDetalleTotal.IdEmisor = oBoleta.eCabecera.rucEmisor;
                                    itemDetalleTotal.Serie = oBoleta.eCabecera.serie;
                                    itemDetalleTotal.Numero = int.Parse(Numero).ToString();
                                    itemDetalleTotal.Amount_CurrencyID = oBoleta.eCabecera.tipoMoneda;

                                    status = new daBoletaDetalleTotal().Guardar(connApi, transaction, itemDetalleTotal);
                                    if (!status) break;
                                }

                                if (status && item.listaPropiedad != null && (oBoleta.eCabecera.idTipoBoleta == "0202" || oBoleta.eCabecera.idTipoBoleta == "0205"))
                                {
                                    foreach (beBoletaDeliveryDetalle itemDelivery in item.listaPropiedad)
                                    {
                                        itemDelivery.IdEmisor = item.IdEmisor;
                                        itemDelivery.Serie = item.serie;
                                        itemDelivery.Numero = item.numero;
                                        itemDelivery.IdDetalle = item.index;
                                        status = new daBoletaDeliveryDetalle().Guardar(connApi, transaction, itemDelivery);
                                        if (!status) break;
                                    }
                                }
                            }
                            if (!status) break;
                        }
                    }

                    if (status && oBoleta.eTotal != null)
                    {
                        oBoleta.eTotal.IdEmisor = oBoleta.eCabecera.rucEmisor;
                        oBoleta.eTotal.serie = oBoleta.eCabecera.serie;
                        oBoleta.eTotal.numero = int.Parse(Numero).ToString();
                        status = new daBoletaTotal().Guardar(connApi, transaction, oBoleta.eTotal);
                    }

                    if (status && oBoleta.lGlobales != null)
                    {
                        foreach (beBoletaGlobal item in oBoleta.lGlobales)
                        {
                            item.IdEmisor = oBoleta.eCabecera.rucEmisor;
                            item.Serie = oBoleta.eCabecera.serie;
                            item.Numero = int.Parse(Numero).ToString();
                            status = new daBoletaGlobal().Guardar(connApi, transaction, item);
                            if (!status) break;
                        }
                    }

                    if (status && oBoleta.lCampoAdicional != null)
                    {
                        foreach (beEmisorCampoAdicionalRegistro item in oBoleta.lCampoAdicional)
                        {
                            item.IdEmisor = oBoleta.eCabecera.rucEmisor;
                            item.Serie = oBoleta.eCabecera.serie;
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
                catch (Exception ex)
                {
                    transaction?.Rollback();
                    throw;
                }

                if (status)
                {
                    oBoleta.eCabecera.numero = int.Parse(Numero);

                    string fecha1 = oBoleta.eCabecera.fechaEmision.Substring(0, 10);
                    DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
                    var nombre = $"{oBoleta.eCabecera.rucEmisor}-{oBoleta.eCabecera.tipoDocEmision}-{oBoleta.eCabecera.serie}-{oBoleta.eCabecera.numero}";
                    var ruta = $"PE/{oBoleta.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oBoleta.eCabecera.tipoDocEmision}/{nombre}";
                    _ = EnviarCola($"{ruta}/{nombre}.json", oBoleta.eCabecera.tipoDocEmision);
                }
            }
            catch (Exception ex)
            {
                status = false;
                string mensaje = ex.ToString();

                if (mensaje.Contains("Execution Timeout Expired") || mensaje.Contains("Operation cancelled by user") || mensaje.Contains("deadlocked"))
                {
                    string fecha1 = oBoleta.eCabecera.fechaEmision.Substring(0, 10);
                    DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
                    var nombre = $"{oBoleta.eCabecera.rucEmisor}-{oBoleta.eCabecera.tipoDocEmision}-{oBoleta.eCabecera.serie}-{oBoleta.eCabecera.numero}";
                    var ruta = $"PE/{oBoleta.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oBoleta.eCabecera.tipoDocEmision}/{nombre}";
                    _ = NoRegistradoenBD($"{oBoleta.eCabecera.rucEmisor}-{oBoleta.eCabecera.serie}-{oBoleta.eCabecera.numero}");

                    _ = ReenvioColaBD($"{ruta}/{nombre}.json", oBoleta.eCabecera.tipoDocEmision);
                }
                _ = LogAsync("GuardarBoleta", ex);
            }

            return status;
        }

    }
}
