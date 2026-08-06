using EsavDoc.Validar.BD.Be.NotaCredito;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.NotaCredito
{
    public class daNotaCredito
    {
        public bool Guardar(SqlConnection oConnection, beNotaCredito oNotaCredito, out string Out_NCre_Numero)
        {
            //Out_NCre_Id = 0;
            Out_NCre_Numero = string.Empty;
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCredito_Guardar", oConnection))
            {
                oCommand.CommandTimeout = 180;
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oNotaCredito.accion);
                //if (oNotaCredito.IdNotaCredito != 0) oCommand.Parameters.AddWithValue("@NCre_IdNotaCredito", oNotaCredito.IdNotaCredito);
                if (oNotaCredito.IdSucursal != null) oCommand.Parameters.AddWithValue("@Sucu_IdSucursal", oNotaCredito.IdSucursal);
                if (oNotaCredito.vUbl != null) oCommand.Parameters.AddWithValue("@NCre_VersionUBL", oNotaCredito.vUbl);
                if (oNotaCredito.vCustomID != null) oCommand.Parameters.AddWithValue("@NCre_Customization", oNotaCredito.vCustomID);
                if (oNotaCredito.serie != null) oCommand.Parameters.AddWithValue("@NCre_Serie", oNotaCredito.serie);
                if (oNotaCredito.numero != 0) oCommand.Parameters.AddWithValue("@NCre_Numero", oNotaCredito.numero);
                if (oNotaCredito.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Ca01_Id", oNotaCredito.tipoDocEmision);
                if (oNotaCredito.fechaEmision != DateTime.MinValue.ToString()) oCommand.Parameters.AddWithValue("@NCre_FechaEmision", DateTime.Parse(oNotaCredito.fechaEmision + ' ' + oNotaCredito.horaEmision));
                if (oNotaCredito.fechaVencimiento != DateTime.MinValue.ToString()) oCommand.Parameters.AddWithValue("@NCre_FechaVencimiento", DateTime.Parse(oNotaCredito.fechaVencimiento));
                if (oNotaCredito.Ca52_Id != null) oCommand.Parameters.AddWithValue("@Ca52_Id", oNotaCredito.Ca52_Id);
                if (oNotaCredito.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Ca02_Id", oNotaCredito.tipoMoneda);
                if (oNotaCredito.serieDocReferencia != null) oCommand.Parameters.AddWithValue("@NCre_Serie_Afectado", oNotaCredito.serieDocReferencia);
                if (oNotaCredito.nroDocReferencia != null) oCommand.Parameters.AddWithValue("@NCre_Numero_Afectado", oNotaCredito.nroDocReferencia);
                if (oNotaCredito.tipoNotaCredito != null) oCommand.Parameters.AddWithValue("@Ca09_Id", oNotaCredito.tipoNotaCredito);
                if (oNotaCredito.motivoEmision != null) oCommand.Parameters.AddWithValue("@NCre_Motivo", oNotaCredito.motivoEmision);
                if (oNotaCredito.serieDocReferencia != null) oCommand.Parameters.AddWithValue("@NCre_Serie_Modifica", oNotaCredito.serieDocReferencia);
                if (oNotaCredito.nroDocReferencia != null) oCommand.Parameters.AddWithValue("@NCre_Numero_Modifica", oNotaCredito.nroDocReferencia);
                if (oNotaCredito.fechaEmisionDocReferencia != DateTime.MinValue.ToString()) oCommand.Parameters.AddWithValue("@NCre_FechaEmision_Modifica", DateTime.Parse(oNotaCredito.fechaEmisionDocReferencia));
                if (oNotaCredito.tipoDocReferencia != null) oCommand.Parameters.AddWithValue("@Ca01_Id_Modifica", oNotaCredito.tipoDocReferencia);
                if (oNotaCredito.Serie_GuiaRemision != null) oCommand.Parameters.AddWithValue("@NCre_Serie_GuiaRemision", oNotaCredito.Serie_GuiaRemision);
                if (oNotaCredito.NroGuiaRemision != null) oCommand.Parameters.AddWithValue("@NCre_Numero_GuiaRemision", oNotaCredito.NroGuiaRemision);
                if (oNotaCredito.Ca01_Id_GuiaRemision != null) oCommand.Parameters.AddWithValue("@Ca01_Id_GuiaRemision", oNotaCredito.Ca01_Id_GuiaRemision);
                if (oNotaCredito.serieGuiaRemision != null) oCommand.Parameters.AddWithValue("@NCre_Serie_Referencia", oNotaCredito.serieGuiaRemision);
                if (oNotaCredito.Numero_Referencia != null) oCommand.Parameters.AddWithValue("@NCre_Numero_Referencia", oNotaCredito.Numero_Referencia);
                if (oNotaCredito.Ca12_Id_Referencia != null) oCommand.Parameters.AddWithValue("@Ca12_Id_Referencia", oNotaCredito.Ca12_Id_Referencia);
                if (oNotaCredito.rucEmisor != null) oCommand.Parameters.AddWithValue("@NCre_IdEmisor", oNotaCredito.rucEmisor);
                if (oNotaCredito.RazonSocialEmisor != null) oCommand.Parameters.AddWithValue("@NCre_RazonSocialEmisor", oNotaCredito.RazonSocialEmisor);
                if (oNotaCredito.IdEmisor_CodigoDomicilio != null) oCommand.Parameters.AddWithValue("@NCre_IdEmisor_CodigoDomicilio", oNotaCredito.IdEmisor_CodigoDomicilio);
                if (oNotaCredito.tipoDocumento != null) oCommand.Parameters.AddWithValue("@Ca06_Cliente", oNotaCredito.tipoDocumento);
                if (oNotaCredito.docIdentidad != null) oCommand.Parameters.AddWithValue("@NCre_IdCliente", oNotaCredito.docIdentidad);
                if (oNotaCredito.razonSocial != null) oCommand.Parameters.AddWithValue("@NCre_RazonSocialCliente", oNotaCredito.razonSocial);
                if (oNotaCredito.ubigeo != null) oCommand.Parameters.AddWithValue("@NCre_UbigeoCliente", oNotaCredito.ubigeo);
                if (oNotaCredito.direccion != null) oCommand.Parameters.AddWithValue("@NCre_DireccionCliente", oNotaCredito.direccion);
                if (oNotaCredito.tDescuento != 0) oCommand.Parameters.AddWithValue("@NCre_AllowanceTotalAmount", oNotaCredito.tDescuento);
                if (oNotaCredito.Ca02_AllowanceTotalAmount != null) oCommand.Parameters.AddWithValue("@Ca02_AllowanceTotalAmount", oNotaCredito.Ca02_AllowanceTotalAmount);
                if (oNotaCredito.ChargeTotalAmount != 0) oCommand.Parameters.AddWithValue("@NCre_ChargeTotalAmount", oNotaCredito.ChargeTotalAmount);
                if (oNotaCredito.Ca02_ChargeTotalAmount != null) oCommand.Parameters.AddWithValue("@Ca02_ChargeTotalAmount", oNotaCredito.Ca02_ChargeTotalAmount);
                if (oNotaCredito.tAnticipo != 0) oCommand.Parameters.AddWithValue("@NCre_PrepaidTotalAmount", oNotaCredito.tAnticipo);
                if (oNotaCredito.Ca02_PrepaidTotalAmount != null) oCommand.Parameters.AddWithValue("@Ca02_PrepaidTotalAmount", oNotaCredito.Ca02_PrepaidTotalAmount);
                if (oNotaCredito.tImporteTotal != 0) oCommand.Parameters.AddWithValue("@NCre_PayableAmount", oNotaCredito.tImporteTotal);
                if (oNotaCredito.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Ca02_PayableAmount", oNotaCredito.tipoMoneda);
                if (oNotaCredito.tValorVenta != 0) oCommand.Parameters.AddWithValue("@NCre_BaseImponible", oNotaCredito.tValorVenta);
                if (oNotaCredito.idEmisorTipoOperacion != null) oCommand.Parameters.AddWithValue("@ETOp_IdEmisorTipoOperacion", oNotaCredito.idEmisorTipoOperacion);
                if (oNotaCredito.email != null) oCommand.Parameters.AddWithValue("@NCre_Correo", oNotaCredito.email);
                if (oNotaCredito.usuario != null) oCommand.Parameters.AddWithValue("@NCre_Usuario", oNotaCredito.usuario);
                //if (oNotaCredito.Fecha != DateTime.MinValue.ToString()) oCommand.Parameters.AddWithValue("@NCre_Fecha", DateTime.Parse(oNotaCredito.Fecha));
                if (!string.IsNullOrWhiteSpace(oNotaCredito.Fecha))
                {
                    string fechaTexto = oNotaCredito.Fecha.Trim();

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
                        oCommand.Parameters.AddWithValue("@NCre_Fecha", fechaConvertida);
                    }
                }
                oCommand.Parameters.AddWithValue("@NCre_Ip", "");
                oCommand.Parameters.AddWithValue("@NCre_Estado", true);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
