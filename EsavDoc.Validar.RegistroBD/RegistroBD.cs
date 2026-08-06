using EsavDoc.Validar.BD.Be.Boleta;
using EsavDoc.Validar.BD.Be.ComunicacionBaja;
using EsavDoc.Validar.BD.Be.DocumentoCobranza;
using EsavDoc.Validar.BD.Be.Factura;
using EsavDoc.Validar.BD.Be.GuiaRemision;
using EsavDoc.Validar.BD.Be.GuiaRemisionTransportista;
using EsavDoc.Validar.BD.Be.NotaCredito;
using EsavDoc.Validar.BD.Be.NotaDebito;
using EsavDoc.Validar.BD.Be.ResumenDiario;
using EsavDoc.Validar.BD.Be.ValeCredito;
using EsavDocValidar.BD.Br.Boleta;
using EsavDocValidar.BD.Br.Commons;
using EsavDocValidar.BD.Br.ComunicacionBaja;
using EsavDocValidar.BD.Br.DocumentoCobranza;
using EsavDocValidar.BD.Br.Factura;
using EsavDocValidar.BD.Br.GuiaRemision;
using EsavDocValidar.BD.Br.GuiaRemisionTransportista;
using EsavDocValidar.BD.Br.NotaCredito;
using EsavDocValidar.BD.Br.NotaDebito;
using EsavDocValidar.BD.Br.ResumenDiario;
using EsavDocValidar.BD.Br.ValeCredito;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EsavDoc.Validar.RegistroBD
{
    public class RegistroBD : brGenerico
    {
        private static readonly int TiempoDeEspera = int.Parse(ConfigurationManager.AppSettings["TiempoDeEspera"]);
        private static readonly string tiposDocumentosConfig = ConfigurationManager.AppSettings["TiposDocumentos"];
        private static readonly List<string> tiposDocumentos = tiposDocumentosConfig?.Split(',').ToList() ?? new List<string>();
        private static readonly Dictionary<string, bool> EstadosProceso = new Dictionary<string, bool>();


        bool GetOcupado(string typeDoc) => EstadosProceso.ContainsKey(typeDoc) && EstadosProceso[typeDoc];

        void SetOcupado(string typeDoc, bool state) => EstadosProceso[typeDoc] = state;

        public void Inicio()
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = System.Globalization.CultureInfo.CreateSpecificCulture("es-Pe");
            foreach (var tipo in tiposDocumentos)
            {
                Task.Run(async () => await Validar(tipo));
            }

            Console.Read();
        }

        async Task Validar(string typeDoc)
        {
            while (!GetOcupado(typeDoc))
            {
                SetOcupado(typeDoc, true);
                LogMensaje($"{DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss")}=> Iniciando Proceso...", ConsoleColor.Cyan);

                var msgcola = await new brCola().RecepcionColaAsync2($"registro-db-{typeDoc}");

                if (msgcola != null && msgcola.Any())
                {
                    try
                    {
                        foreach (var item in msgcola)
                        {
                            string mensaje = item.Body.ToString();
                            byte[] bytes = Convert.FromBase64String(mensaje);

                            Encoding sourceEncoding = Encoding.GetEncoding(1252);
                            Encoding targetEncoding = Encoding.UTF8;
                            string resultado = targetEncoding.GetString(Encoding.Convert(sourceEncoding, targetEncoding, bytes));

                            if (!string.IsNullOrWhiteSpace(resultado))
                            {
                                using (var ms = new MemoryStream())
                                {
                                    DescargaArchivo(ms, "", resultado);
                                    ms.Position = 0;

                                    using (var reader = new StreamReader(ms, Encoding.GetEncoding(1252)))
                                    {
                                        string jsonAnsi = await reader.ReadToEndAsync();
                                        object documento = ConvertirJsonAObjeto(typeDoc, jsonAnsi);

                                        if (documento != null)
                                        {
                                            await ProcesarDocumentoValidoAsync(
                                                typeDoc,
                                                documento as beBoletaObj,
                                                documento as beFacturaObj,
                                                documento as beComunicacionBajaObj,
                                                documento as beResumenDiarioObj,
                                                documento as beGuiaRemisionObjv2,
                                                documento as beGuiaTransportistaObj,
                                                documento as beNotaCreditoObj,
                                                documento as beNotaDebitoObj,
                                                documento as beDocumentoCobranzaObj,
                                                documento as beValeCreditoObj
                                            );
                                        }
                                    }
                                }
                            }

                            await new brCola().EliminarMensajeColaAsync($"registro-db-{typeDoc}", item.MessageId, item.PopReceipt);
                        }
                    }
                    catch (Exception ex)
                    {
                        await LogAsync("ValidarMsg", ex);
                    }
                }
                else
                {
                    LogMensaje($"Cola registro-db-{typeDoc} vacía", ConsoleColor.Gray);
                    await Task.Delay(TiempoDeEspera * 1000);
                }
                SetOcupado(typeDoc, false);
            }
        }

        private object ConvertirJsonAObjeto(string tipoDoc, string json)
        {
            try
            {
                switch (tipoDoc)
                {
                    case "03":
                        return JsonSerializer.Deserialize<beBoletaObj>(json);
                    case "01":
                        return JsonSerializer.Deserialize<beFacturaObj>(json);
                    case "ra":
                        return JsonSerializer.Deserialize<beComunicacionBajaObj>(json);
                    case "rc":
                        return JsonSerializer.Deserialize<beResumenDiarioObj>(json);
                    case "09":
                        return JsonSerializer.Deserialize<beGuiaRemisionObjv2>(json);
                    case "31":
                        return JsonSerializer.Deserialize<beGuiaTransportistaObj>(json);
                    case "07":
                        return JsonSerializer.Deserialize<beNotaCreditoObj>(json);
                    case "08":
                        return JsonSerializer.Deserialize<beNotaDebitoObj>(json);
                    case "99":
                        return JsonSerializer.Deserialize<beDocumentoCobranzaObj>(json);
                    case "105":
                        return JsonSerializer.Deserialize<beValeCreditoObj>(json);
                    default:
                        LogMensaje($"Error: Tipo de documento '{tipoDoc}' no reconocido", ConsoleColor.Red);
                        return null;
                }
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al deserializar JSON para {tipoDoc}: {ex.Message}", ConsoleColor.Red);
                return null;
            }
        }
        private async Task ProcesarDocumentoValidoAsync(
            string tipoDoc,
            beBoletaObj boleta,
            beFacturaObj factura,
            beComunicacionBajaObj RA,
            beResumenDiarioObj RC,
            beGuiaRemisionObjv2 guiaRemision,
            beGuiaTransportistaObj guiaTransportista,
            beNotaCreditoObj notacredito,
            beNotaDebitoObj notadebito, beDocumentoCobranzaObj documentoCobraza,
            beValeCreditoObj valecredito)
        {
            if (string.IsNullOrEmpty(tipoDoc))
            {
                LogMensaje("Error: tipoDoc es nulo o vacío", ConsoleColor.Red);
                return;
            }

            var procesadores = new Dictionary<string, Func<Task<(bool guardado, string comprobante)>>>()
                {
                    { "03", () => boleta != null ? GuardarBoletaAsync(boleta) : Task.FromResult((false, "")) },
                    { "01", () => factura != null ? GuardarFacturaAsync(factura) : Task.FromResult((false, "")) },
                    { "ra", () => RA != null ? GuardarComunicacionBajaAsync(RA) : Task.FromResult((false, "")) },
                    { "rc", () => RC != null ? GuardarResumenDiarioAsync(RC) : Task.FromResult((false, "")) },
                    { "09", () => guiaRemision != null ? GuardarGuiaRemisionAsync(guiaRemision) : Task.FromResult((false, "")) },
                    { "31", () => guiaTransportista != null ? GuardarGuiaRemisionTransportistaAsync(guiaTransportista) : Task.FromResult((false, "")) },
                    { "07", () => notacredito != null ? GuardarNotaCreditoAsync(notacredito) : Task.FromResult((false, "")) },
                    { "08", () => notadebito != null ? GuardarNotaDebitoAsync(notadebito) : Task.FromResult((false, "")) },
                    { "99", () => documentoCobraza != null ? GuardarDocumentoCobranzaAsync(documentoCobraza) : Task.FromResult((false, "")) },
                    { "105", () => valecredito != null ? GuardarValeCreditoAsync(valecredito) : Task.FromResult((false, "")) }
                };

            if (procesadores.TryGetValue(tipoDoc, out var procesador))
            {
                var (guardado, comprobante) = await procesador();
                string resultado = guardado ? "Comprobante Registrado en DB" : "Error al generar";
                LogMensaje($"{resultado}: {comprobante}", guardado ? ConsoleColor.Green : ConsoleColor.Red);
            }
            else
            {
                LogMensaje($"Error: Tipo de documento '{tipoDoc}' no reconocido", ConsoleColor.Red);
            }
        }
        private Task<(bool guardado, string comprobante)> GuardarBoletaAsync(beBoletaObj boleta)
        {
            try
            {
                bool guardado = boleta == null ? false : new brBoleta().Guardar_(boleta);

                string comprobante = boleta == null && guardado == false ? "" : $"{boleta.eCabecera.rucEmisor}-{boleta.eCabecera.serie}-{boleta.eCabecera.numero}";

                return Task.FromResult((guardado, comprobante));
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar la boleta: {ex.Message}", ConsoleColor.Red);
                return Task.FromResult((false, "GuardarBoletaAsync"));
            }
        }
        private async Task<(bool guardado, string comprobante)> GuardarGuiaRemisionAsync(beGuiaRemisionObjv2 guiaRemision)
        {
            try
            {
                bool guardado = guiaRemision == null ? false : new brGuiaRemision().Guardar(guiaRemision);

                string comprobante = guiaRemision == null && guardado == false ? "" : $"{guiaRemision.eRemitente.rucEmisor}-{guiaRemision.eRemitente.serie}-{guiaRemision.eRemitente.numero}";

                return (guardado, comprobante);
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar la Guia Remision: {ex.Message}", ConsoleColor.Red);
                return (false, "GuardarGuiaRemisionAsync");
            }
        }
        private async Task<(bool guardado, string comprobante)> GuardarGuiaRemisionTransportistaAsync(beGuiaTransportistaObj guiaRemisionTransportista)
        {
            try
            {
                bool guardado = guiaRemisionTransportista == null ? false : new brGuiaTransportista().Guardar(guiaRemisionTransportista);

                string comprobante = guiaRemisionTransportista == null && guardado == false ? "" : $"{guiaRemisionTransportista.eTransportista.rucEmisor}-{guiaRemisionTransportista.eTransportista.serie}-{guiaRemisionTransportista.eTransportista.numero}";

                return (guardado, comprobante);
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar la Guia Remision Transportista: {ex.Message}", ConsoleColor.Red);
                return (false, "GuardarGuiaRemisionTransportistaAsync");
            }
        }
        private async Task<(bool guardado, string comprobante)> GuardarNotaCreditoAsync(beNotaCreditoObj notaCredito)
        {
            try
            {
                bool guardado = notaCredito == null ? false : new brNotaCredito().Guardar(notaCredito);

                string comprobante = notaCredito == null && guardado == false ? "" : $"{notaCredito.eCabecera.rucEmisor}-{notaCredito.eCabecera.serie}-{notaCredito.eCabecera.numero}";

                return (guardado, comprobante);
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar la Nota Credito: {ex.Message}", ConsoleColor.Red);
                return (false, "GuardarNotaCreditoAsync");
            }
        }
        private async Task<(bool guardado, string comprobante)> GuardarNotaDebitoAsync(beNotaDebitoObj notadebito)
        {
            try
            {
                bool guardado = notadebito == null ? false : new brNotaDebito().Guardar(notadebito);

                string comprobante = notadebito == null && guardado == false ? "" : $"{notadebito.eCabecera.rucEmisor}-{notadebito.eCabecera.serie}-{notadebito.eCabecera.numero}";

                return (guardado, comprobante);
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar la Nota Debito: {ex.Message}", ConsoleColor.Red);
                return (false, "GuardarNotaDebitoAsync");
            }
        }
        private async Task<(bool guardado, string comprobante)> GuardarFacturaAsync(beFacturaObj factura)
        {
            try
            {
                bool guardado = factura == null ? false : new brFactura().Guardar_(factura);

                string comprobante = factura == null && guardado == false ? "" : $"{factura.eCabecera.rucEmisor}-{factura.eCabecera.serie}-{factura.eCabecera.numero}";

                return (guardado, comprobante);
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar la factura: {ex.Message}", ConsoleColor.Red);
                return (false, "GuardarFacturaAsync");
            }
        }
        private async Task<(bool guardado, string comprobante)> GuardarComunicacionBajaAsync(beComunicacionBajaObj RA)
        {
            try
            {
                if (RA == null || string.IsNullOrEmpty(RA.eCabBaja.tipoDocEmision))
                    return (false, "");

                bool guardadoRA = new brComunicacionBaja().Guardar(RA, out string numero);
                string comprobanteRA = $"{RA.eCabBaja.rucEmisor}-{RA.eCabBaja.serie}-{numero}";

                return (guardadoRA, comprobanteRA);
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar la anulación: {ex.Message}", ConsoleColor.Red);
                return (false, "GuardarComunicacionBajaAsync");
            }
        }
        private Task<(bool guardado, string comprobante)> GuardarResumenDiarioAsync(beResumenDiarioObj RC)
        {
            try
            {
                if (RC == null || string.IsNullOrEmpty(RC.eCabBaja.tipoDocEmision))
                    return Task.FromResult((false, ""));

                bool guardadoRC = new brResumenDiario().Guardar(RC, out string numero);
                string comprobanteRC = $"{RC.eCabBaja.rucEmisor}-{RC.eCabBaja.serie}-{numero}";

                return Task.FromResult((guardadoRC, comprobanteRC));
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar la anulación: {ex.Message}", ConsoleColor.Red);
                return Task.FromResult((false, "GuardarResumenDiarioAsync"));
            }
        }
        private Task<(bool guardado, string comprobante)> GuardarDocumentoCobranzaAsync(beDocumentoCobranzaObj documentoCobranza)
        {
            try
            {
                bool guardado = documentoCobranza == null ? false : new brDocumentoCobranza().Guardar(documentoCobranza);

                string comprobante = documentoCobranza == null && guardado == false ? "" : $"{documentoCobranza.eCabecera.rucEmisor}-{documentoCobranza.eCabecera.serie}-{documentoCobranza.eCabecera.numero}";

                return Task.FromResult((guardado, comprobante));
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar la DocumentoCobranza: {ex.Message}", ConsoleColor.Red);
                return Task.FromResult((false, "GuardarDocumentoCobranzaAsync"));
            }
        }
        private Task<(bool guardado, string comprobante)> GuardarValeCreditoAsync(beValeCreditoObj valeCredito)
        {
            try
            {
                bool guardado = valeCredito == null ? false : new brValeCredito().Guardar(valeCredito);

                string comprobante = valeCredito == null && guardado == false ? "" : $"{valeCredito.eCabecera.rucEmisor}-{valeCredito.eCabecera.serie}-{valeCredito.eCabecera.numero}";

                return Task.FromResult((guardado, comprobante));
            }
            catch (Exception ex)
            {
                LogMensaje($"Error al guardar ValeCredito: {ex.Message}", ConsoleColor.Red);
                return Task.FromResult((false, "GuardarValeCreditoAsync"));
            }
        }

    }
}
