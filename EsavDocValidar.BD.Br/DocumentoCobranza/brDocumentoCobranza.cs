using EsavDoc.Validar.BD.Be.Commons;
using EsavDoc.Validar.BD.Be.DocumentoCobranza;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Da.Commons;
using EsavDocValidar.BD.Da.DocumentoCobranza;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Transactions;

namespace EsavDocValidar.BD.Br.DocumentoCobranza
{
    public class brDocumentoCobranza : brGenerico
    {
        public bool Guardar(beDocumentoCobranzaObj objDocumentoCobranza)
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

                        status = new daDocumentoCobranza().Guardar(connApi, objDocumentoCobranza.eCabecera, objDocumentoCobranza.eTotal);
                        Numero = objDocumentoCobranza.eCabecera.numero.ToString();
                        #region Productos
                        if (status)
                        {
                            if (objDocumentoCobranza.lDetalle != null)
                            {
                                foreach (beDocumentoCobranzaDetalle item in objDocumentoCobranza.lDetalle)
                                {
                                    item.IdEmisor = objDocumentoCobranza.eCabecera.rucEmisor;
                                    item.Serie = objDocumentoCobranza.eCabecera.serie;
                                    item.Numero = int.Parse(Numero).ToString();
                                    status = new daDocumentoCobranzaDetalle().Guardar(connApi, item);
                                }
                            }
                        }
                        #endregion Productos
                        #region Campos Adicionales
                        if (status)
                        {
                            if (objDocumentoCobranza.lCampoAdicional != null)
                            {
                                foreach (beEmisorCampoAdicionalRegistro item in objDocumentoCobranza.lCampoAdicional)
                                {
                                    item.IdEmisor = objDocumentoCobranza.eCabecera.rucEmisor;
                                    item.Serie = objDocumentoCobranza.eCabecera.serie;
                                    item.Numero = int.Parse(Numero);
                                    status = new daEmisorCampoAdicionalRegistro().Guardar(connApi, item);

                                    if (!status)
                                    {
                                        scope.Dispose();
                                        break;
                                    }
                                }
                            }
                        }
                        #endregion Campos Adicionales

                        if (status) scope.Complete();

                        connApi.Dispose();
                        connApi.Close();
                    }
                }
                beDocumentoCobranzaObj _objCola = new beDocumentoCobranzaObj() { eCabecera = objDocumentoCobranza.eCabecera, lCampoAdicional = objDocumentoCobranza.lCampoAdicional, lDetalle = objDocumentoCobranza.lDetalle, eTotal = objDocumentoCobranza.eTotal };

                var nombre = $"{objDocumentoCobranza.eCabecera.rucEmisor}-{objDocumentoCobranza.eCabecera.tipoDocEmision}-{objDocumentoCobranza.eCabecera.serie}-{Convert.ToInt32(objDocumentoCobranza.eCabecera.numero)}";
                string fecha1 = objDocumentoCobranza.eCabecera.fechaEmision.Substring(0, 10);
                DateTime dt1 = DateTime.Parse(fecha1, CultureInfo.GetCultureInfo("es-ES"));
                var ruta = $"PE\\{objDocumentoCobranza.eCabecera.rucEmisor}\\{dt1.Year}\\{dt1.Month}\\{dt1.Day}\\{objDocumentoCobranza.eCabecera.tipoDocEmision}\\{nombre}";
                JsonSerializerSettings jsonSettings = new JsonSerializerSettings();
                jsonSettings.DateFormatHandling = DateFormatHandling.IsoDateFormat;
                jsonSettings.DateTimeZoneHandling = DateTimeZoneHandling.Utc;
                jsonSettings.Converters.Add(new IsoDateTimeConverter() { DateTimeFormat = "dd-MM-yyyy" });
                string json_ = JsonConvert.SerializeObject(_objCola, jsonSettings);
                byte[] bytes = Encoding.GetEncoding(1252).GetBytes(json_);
                Stream str = new MemoryStream(bytes);
                _ = SubirJson(ruta, $"{nombre}.json", str);
                _ = EnviarColaPDF($"E:\\{ruta}\\{nombre}.json", objDocumentoCobranza.eCabecera.tipoDocEmision);

            }
            catch (Exception ex)
            {
                status = false;
                _ = LogAsync("brDocumentoCobranza", ex);
            }
            finally
            {
                if (connApi.State == System.Data.ConnectionState.Open) connApi.Close();
            }
            return status;
        }
    }
}
