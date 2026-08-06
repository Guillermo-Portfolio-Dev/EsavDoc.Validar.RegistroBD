using EsavDoc.Validar.BD.Be.NotaDebito;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.NotaDebito
{
    public class daNotaDebito
    {
        public bool Guardar(SqlConnection oConnection, beNotaDebito oNotaDebito, out string Out_NDeb_Numero)
        {
            Out_NDeb_Numero = string.Empty;
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebito_Guardar", oConnection))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oNotaDebito.accion);
                if (oNotaDebito.IdSucursal != null) oCommand.Parameters.AddWithValue("@Sucu_IdSucursal", oNotaDebito.IdSucursal);
                if (oNotaDebito.vUbl != null) oCommand.Parameters.AddWithValue("@NDeb_VersionUBL", oNotaDebito.vUbl);
                if (oNotaDebito.vCustomID != null) oCommand.Parameters.AddWithValue("@NDeb_Customization", oNotaDebito.vCustomID);
                if (oNotaDebito.serie != null) oCommand.Parameters.AddWithValue("@NDeb_Serie", oNotaDebito.serie);
                if (oNotaDebito.numero != 0) oCommand.Parameters.AddWithValue("@NDeb_Numero", oNotaDebito.numero);
                if (oNotaDebito.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Ca01_Id", oNotaDebito.tipoDocEmision);
                if (oNotaDebito.fechaEmision != rngMax.ToString("dd-MM-yyyy HH:mm:ss")) oCommand.Parameters.AddWithValue("@NDeb_FechaEmision", DateTime.Parse(oNotaDebito.fechaEmision + ' ' + oNotaDebito.horaEmision));
                if (oNotaDebito.fechaVencimiento != rngMax.ToString("dd-MM-yyyy HH:mm:ss")) oCommand.Parameters.AddWithValue("@NDeb_FechaVencimiento", DateTime.Parse(oNotaDebito.fechaVencimiento));
                if (oNotaDebito.Ca52_Id != null) oCommand.Parameters.AddWithValue("@Ca52_Id", oNotaDebito.Ca52_Id);
                if (oNotaDebito.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Ca02_Id", oNotaDebito.tipoMoneda);
                if (oNotaDebito.serieDocReferencia != null) oCommand.Parameters.AddWithValue("@NDeb_Serie_Afectado", oNotaDebito.serieDocReferencia);
                if (oNotaDebito.nroDocReferencia != null) oCommand.Parameters.AddWithValue("@NDeb_Numero_Afectado", oNotaDebito.nroDocReferencia);
                if (oNotaDebito.tipoNotaDebito != null) oCommand.Parameters.AddWithValue("@Ca09_Id", oNotaDebito.tipoNotaDebito);
                if (oNotaDebito.motivoEmision != null) oCommand.Parameters.AddWithValue("@NDeb_Motivo", oNotaDebito.motivoEmision);
                if (oNotaDebito.serieDocReferencia != null) oCommand.Parameters.AddWithValue("@NDeb_Serie_Modifica", oNotaDebito.serieDocReferencia);
                if (oNotaDebito.nroDocReferencia != null) oCommand.Parameters.AddWithValue("@NDeb_Numero_Modifica", oNotaDebito.nroDocReferencia);
                if (!string.IsNullOrWhiteSpace(oNotaDebito.fechaEmisionDocReferencia) && oNotaDebito.fechaEmisionDocReferencia != DateTime.MinValue.ToString())
                    oCommand.Parameters.AddWithValue("@NDeb_FechaEmision_Modifica", DateTime.Parse(oNotaDebito.fechaEmisionDocReferencia));
                if (oNotaDebito.tipoDocReferencia != null) oCommand.Parameters.AddWithValue("@Ca01_Id_Modifica", oNotaDebito.tipoDocReferencia);
                if (oNotaDebito.serieGuiaRemision != null) oCommand.Parameters.AddWithValue("@NDeb_Serie_GuiaRemision", oNotaDebito.serieGuiaRemision);
                if (oNotaDebito.Numero_GuiaRemision != null) oCommand.Parameters.AddWithValue("@NDeb_Numero_GuiaRemision", oNotaDebito.Numero_GuiaRemision);
                if (oNotaDebito.Ca01_Id_GuiaRemision != null) oCommand.Parameters.AddWithValue("@Ca01_Id_GuiaRemision", oNotaDebito.Ca01_Id_GuiaRemision);
                if (oNotaDebito.Serie_Referencia != null) oCommand.Parameters.AddWithValue("@NDeb_Serie_Referencia", oNotaDebito.Serie_Referencia);
                if (oNotaDebito.NroGuiaRemision != null) oCommand.Parameters.AddWithValue("@NDeb_Numero_Referencia", oNotaDebito.NroGuiaRemision);
                if (oNotaDebito.Ca12_Id_Referencia != null) oCommand.Parameters.AddWithValue("@Ca12_Id_Referencia", oNotaDebito.Ca12_Id_Referencia);
                if (oNotaDebito.rucEmisor != null) oCommand.Parameters.AddWithValue("@NDeb_IdEmisor", oNotaDebito.rucEmisor);
                if (oNotaDebito.RazonSocialEmisor != null) oCommand.Parameters.AddWithValue("@NDeb_RazonSocialEmisor", oNotaDebito.RazonSocialEmisor);
                if (oNotaDebito.CodigoLocalSunat != null) oCommand.Parameters.AddWithValue("@NDeb_IdEmisor_CodigoDomicilio", oNotaDebito.CodigoLocalSunat);
                if (oNotaDebito.tipoDocumento != null) oCommand.Parameters.AddWithValue("@Ca06_Cliente", oNotaDebito.tipoDocumento);
                if (oNotaDebito.docIdentidad != null) oCommand.Parameters.AddWithValue("@NDeb_IdCliente", oNotaDebito.docIdentidad);
                if (oNotaDebito.razonSocial != null) oCommand.Parameters.AddWithValue("@NDeb_RazonSocialCliente", oNotaDebito.razonSocial);
                if (oNotaDebito.distritoId != null) oCommand.Parameters.AddWithValue("@NDeb_UbigeoCliente", oNotaDebito.distritoId);
                if (oNotaDebito.direccion != null) oCommand.Parameters.AddWithValue("@NDeb_DireccionCliente", oNotaDebito.direccion);
                if (oNotaDebito.tDescuento != 0) oCommand.Parameters.AddWithValue("@NDeb_AllowanceTotalAmount", oNotaDebito.tDescuento);
                if (oNotaDebito.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Ca02_AllowanceTotalAmount", oNotaDebito.tipoMoneda);
                if (oNotaDebito.tOtrosCargos != 0) oCommand.Parameters.AddWithValue("@NDeb_ChargeTotalAmount", oNotaDebito.tOtrosCargos);
                if (oNotaDebito.Ca02_ChargeTotalAmount != null) oCommand.Parameters.AddWithValue("@Ca02_ChargeTotalAmount", oNotaDebito.Ca02_ChargeTotalAmount);
                if (oNotaDebito.tAnticipo != 0) oCommand.Parameters.AddWithValue("@NDeb_PrepaidTotalAmount", oNotaDebito.tAnticipo);
                if (oNotaDebito.Ca02_PrepaidTotalAmount != null) oCommand.Parameters.AddWithValue("@Ca02_PrepaidTotalAmount", oNotaDebito.Ca02_PrepaidTotalAmount);
                if (oNotaDebito.tImporteTotal != 0) oCommand.Parameters.AddWithValue("@NDeb_PayableAmount", oNotaDebito.tImporteTotal);
                if (oNotaDebito.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Ca02_PayableAmount", oNotaDebito.tipoMoneda);
                if (oNotaDebito.tValorVenta != 0) oCommand.Parameters.AddWithValue("@NDeb_BaseImponible", oNotaDebito.tValorVenta);
                if (oNotaDebito.idEmisorTipoOperacion != null) oCommand.Parameters.AddWithValue("@ETOp_IdEmisorTipoOperacion", oNotaDebito.idEmisorTipoOperacion);
                if (oNotaDebito.email != null) oCommand.Parameters.AddWithValue("@NDeb_Correo", oNotaDebito.email);
                if (oNotaDebito.usuario != null) oCommand.Parameters.AddWithValue("@NDeb_Usuario", oNotaDebito.usuario);
                //if (oNotaDebito.Fecha != DateTime.MinValue.ToString()) oCommand.Parameters.AddWithValue("@NDeb_Fecha", DateTime.Parse(oNotaDebito.Fecha));
                if (!string.IsNullOrWhiteSpace(oNotaDebito.Fecha))
                {
                    string fechaTexto = oNotaDebito.Fecha.Trim();

                    // Normalizar AM/PM si existen
                    fechaTexto = fechaTexto
                        .Replace("p. m.", "PM")
                        .Replace("a. m.", "AM")
                        .Replace("p.m.", "PM")
                        .Replace("a.m.", "AM");

                    string[] formatos = new[]
                  {
                        "dd/MM/yyyy HH:mm:ss",
                        "dd/MM/yyyy hh:mm:ss tt",
                        "d/M/yyyy HH:mm:ss"
                    };

                    if (DateTime.TryParseExact(
                    fechaTexto,
                    formatos,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime fechaConvertida))
                    {
                        oCommand.Parameters.AddWithValue("@NDeb_Fecha", fechaConvertida);
                    }

                }
                if (oNotaDebito.Ip != null) oCommand.Parameters.AddWithValue("@NDeb_Ip", oNotaDebito.Ip);
                oCommand.Parameters.AddWithValue("@NDeb_Estado", oNotaDebito.Estado);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);
            }
            return Guardado;
        }
    }
}
