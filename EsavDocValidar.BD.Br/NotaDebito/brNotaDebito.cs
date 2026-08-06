using EsavDoc.Validar.BD.Be.Commons;
using EsavDoc.Validar.BD.Be.NotaDebito;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.Commons;
using EsavDocValidar.BD.Da.NotaDebito;
using System;
using System.Globalization;
using System.Transactions;

namespace EsavDocValidar.BD.Br.NotaDebito
{
    public class brNotaDebito : brGenerico
    {
        public bool Guardar(beNotaDebitoObj oNotaDebito)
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
                        oNotaDebito.eCabecera.tipoCambio = oNotaDebito.eCabecera.tipoCambio;
                        status = new daNotaDebito().Guardar(connApi, oNotaDebito.eCabecera, out Numero);

                        if (status)
                        {
                            if (oNotaDebito.lDetalle != null)
                            {
                                foreach (beNotaDebitoDetalle item in oNotaDebito.lDetalle)
                                {
                                    item.IdEmisor = oNotaDebito.eCabecera.rucEmisor;
                                    item.serie = oNotaDebito.eCabecera.serie;
                                    item.numero = oNotaDebito.eCabecera.numero.ToString();
                                    //item.IdNotaCredito = IdNotaCredito;
                                    status = new daNotaDebitoDetalle().Guardar(connApi, item);
                                    if (!status) break;
                                }
                            }
                        }
                        if (status)
                        {
                            //Ingreso de Impuestos
                            if (oNotaDebito.eTotal != null)
                            {
                                oNotaDebito.eTotal.IdEmisor = oNotaDebito.eCabecera.rucEmisor;
                                oNotaDebito.eTotal.serie = oNotaDebito.eCabecera.serie;
                                oNotaDebito.eTotal.numero = oNotaDebito.eCabecera.numero.ToString();
                                oNotaDebito.eTotal.codigotGratuita = oNotaDebito.eTotal.tGratuita > 0 ? oNotaDebito.eTotal.codigotGratuita : null;
                                status = new daNotaDebitoImpuesto().Guardar(connApi, oNotaDebito.eTotal);
                            }
                        }
                        if (status)
                        {
                            //Ingreso de Campos Adicionales
                            if (oNotaDebito.lCampoAdicional != null)
                            {
                                foreach (beEmisorCampoAdicionalRegistro item in oNotaDebito.lCampoAdicional)
                                {
                                    item.IdEmisor = oNotaDebito.eCabecera.rucEmisor;
                                    item.Serie = oNotaDebito.eCabecera.serie;
                                    item.Numero = oNotaDebito.eCabecera.numero;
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

                string fecha1 = oNotaDebito.eCabecera.fechaEmision.Substring(0, 10);
                var dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-PE"));

                var nombre = $"{oNotaDebito.eCabecera.rucEmisor}-{oNotaDebito.eCabecera.tipoDocEmision}-{oNotaDebito.eCabecera.serie}-{oNotaDebito.eCabecera.numero}";
                var ruta = $"PE/{oNotaDebito.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oNotaDebito.eCabecera.tipoDocEmision}/{nombre}";

                System.Text.Encoding Ansi1252 = System.Text.Encoding.GetEncoding(1252);
                _ = EnviarCola($"{ruta}/{nombre}.json", oNotaDebito.eCabecera.tipoDocEmision);
            }
            catch (Exception ex)
            {
                status = false;
                string mensaje = ex.ToString();

                if (mensaje.Contains("Execution Timeout Expired") || mensaje.Contains("Operation cancelled by user"))
                {
                    string fecha1 = oNotaDebito.eCabecera.fechaEmision.Substring(0, 10);
                    DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
                    var nombre = $"{oNotaDebito.eCabecera.rucEmisor}-{oNotaDebito.eCabecera.tipoDocEmision}-{oNotaDebito.eCabecera.serie}-{oNotaDebito.eCabecera.numero}";
                    var ruta = $"PE/{oNotaDebito.eCabecera.rucEmisor}/{dt1.Year}/{dt1.Month}/{dt1.Day}/{oNotaDebito.eCabecera.tipoDocEmision}/{nombre}";
                    _ = NoRegistradoenBD($"{oNotaDebito.eCabecera.rucEmisor}-{oNotaDebito.eCabecera.serie}-{oNotaDebito.eCabecera.numero}");

                    _ = ReenvioColaBD($"{ruta}/{nombre}.json", oNotaDebito.eCabecera.tipoDocEmision);
                }

                _ = LogAsync("brNotaDebito-Guardar", ex);
            }
            finally
            {
                if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
            }
            return status;
        }
    }
}
