using EsavDoc.Validar.BD.Be.Commons;
using EsavDoc.Validar.BD.Be.ValeCredito;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.Commons;
using EsavDocValidar.BD.Da.ValeCredito;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Transactions;

namespace EsavDocValidar.BD.Br.ValeCredito
{
    public class brValeCredito : brGenerico
    {
        public bool Guardar(beValeCreditoObj objValeCredito)
        {
            bool status = false;
            string Numero = "";
            //IdValeCredito = 0;

            try
            {
                using (TransactionScope scope = new TransactionScope())
                {
                    using (connApi)
                    {

                        connApi.Open();
                        status = new daValeCredito().Guardar(connApi, objValeCredito.eCabecera);
                        Numero = objValeCredito.eCabecera.numero.ToString();
                        if (status)
                        {
                            if (objValeCredito.lDetalle != null)
                            {
                                foreach (beValeCreditoDetalle item in objValeCredito.lDetalle)
                                {
                                    item.IdEmisor = objValeCredito.eCabecera.rucEmisor;
                                    item.serie = objValeCredito.eCabecera.serie;
                                    item.numero = int.Parse(Numero).ToString();
                                    status = new daValeCreditoDetalle().Guardar(connApi, item);
                                }
                            }
                        }

                        if (status)
                        {
                            if (objValeCredito.lCampoAdicional != null)
                            {
                                foreach (beEmisorCampoAdicionalRegistro item in objValeCredito.lCampoAdicional)
                                {
                                    item.IdEmisor = objValeCredito.eCabecera.rucEmisor;
                                    item.Serie = objValeCredito.eCabecera.serie;
                                    item.Numero = int.Parse(Numero);
                                    //item.IdDocumento = IdValeCredito;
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
                beValeCreditoObj _objCola = new beValeCreditoObj() { eCabecera = objValeCredito.eCabecera, lCampoAdicional = objValeCredito.lCampoAdicional, lDetalle = objValeCredito.lDetalle, eTotal = objValeCredito.eTotal };

                var nombre = $"{objValeCredito.eCabecera.rucEmisor}-{objValeCredito.eCabecera.tipoDocEmision}-{objValeCredito.eCabecera.serie}-{Convert.ToInt32(objValeCredito.eCabecera.numero)}";
                string fecha1 = objValeCredito.eCabecera.fechaEmision.Substring(0, 10);
                DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
                var ruta = $"PE\\{objValeCredito.eCabecera.rucEmisor}\\{dt1.Year}\\{dt1.Month}\\{dt1.Day}\\{objValeCredito.eCabecera.tipoDocEmision}\\{nombre}";
                JsonSerializerSettings jsonSettings = new JsonSerializerSettings();
                jsonSettings.DateFormatHandling = DateFormatHandling.IsoDateFormat;
                jsonSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                jsonSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "dd-MM-yyyy" });
                string json_ = JsonConvert.SerializeObject(_objCola, jsonSettings);
                byte[] bytes = Encoding.GetEncoding(1252).GetBytes(json_);
                Stream str = new MemoryStream(bytes);
                _ = SubirJson(ruta, $"{nombre}.json", str);
                _ = EnviarColaPDF($"E:\\{ruta}\\{nombre}.json", objValeCredito.eCabecera.tipoDocEmision);

            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("brValeCredito", ex);
            }
            finally
            {
                if (conn.State == System.Data.ConnectionState.Open) conn.Close();
            }
            return status;
        }
    }
}
