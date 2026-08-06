using EsavDoc.Validar.BD.Be.Boleta;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoletaAnticipada
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction sqlTransaction, beBoletaAnticipada oBoleta)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaDocumentoAnticipado_Guardar", oConnection, sqlTransaction))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                if (oBoleta.rucEmisor != null) oCommand.Parameters.AddWithValue("@Bole_IdEmisor", oBoleta.rucEmisor);
                if (oBoleta.tipoDocCliente != null) oCommand.Parameters.AddWithValue("@BDAn_TipoDocCliente", oBoleta.tipoDocCliente);
                if (oBoleta.docCliente != null) oCommand.Parameters.AddWithValue("@BDAn_DocCliente", oBoleta.docCliente);
                if (oBoleta.nombreCliente != null) oCommand.Parameters.AddWithValue("@BDAn_NombreCliente", oBoleta.nombreCliente);
                if (oBoleta.serie != null) oCommand.Parameters.AddWithValue("@Bole_Serie", oBoleta.serie);
                if (oBoleta.numero != null) oCommand.Parameters.AddWithValue("@Bole_Numero", oBoleta.numero);
                if (oBoleta.identificadorPago != null) oCommand.Parameters.AddWithValue("@BDAn_IdentPago", oBoleta.identificadorPago);
                if (oBoleta.gravadoAnticipo != 0) oCommand.Parameters.AddWithValue("@BDAn_Gravado", oBoleta.gravadoAnticipo);
                if (oBoleta.exoneradoAnticipo != 0) oCommand.Parameters.AddWithValue("@BDAn_Exonerado", oBoleta.exoneradoAnticipo);
                if (oBoleta.inafectoAnticipo != 0) oCommand.Parameters.AddWithValue("@BDAn_Inafecto", oBoleta.inafectoAnticipo);
                if (oBoleta.iscAnticipo != 0) oCommand.Parameters.AddWithValue("@BDAn_ISC", oBoleta.iscAnticipo);
                if (oBoleta.igvAnticipo != 0) oCommand.Parameters.AddWithValue("@BDAn_IGV", oBoleta.igvAnticipo);
                if (oBoleta.montoAnticipado != 0) oCommand.Parameters.AddWithValue("@BDAn_MontoAnticipado", oBoleta.montoAnticipado);
                if (oBoleta.moneda != null) oCommand.Parameters.AddWithValue("@BDAn_MonedaAnticipado", oBoleta.moneda);
                if (oBoleta.fechaPago != rngMax.ToString("dd-MM-yyyy HH:mm:ss")) oCommand.Parameters.AddWithValue("@BDAn_FechaPago", Convert.ToDateTime(oBoleta.fechaPago));
                oCommand.Parameters.AddWithValue("@Externo", oBoleta.externo);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
        public bool ActualizarMontoBoletaAnticipo(SqlConnection oConnection, SqlTransaction sqlTransaction, decimal MontoConsumo, string IdEmisor, string Tipo, string Serie, int Numero)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspServicio_Anticipo_ActualizarMontoPendiente", oConnection, sqlTransaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@MontoConsumido", MontoConsumo);
                oCommand.Parameters.AddWithValue("@IdEmisor", IdEmisor);
                oCommand.Parameters.AddWithValue("@Tipo", Tipo);
                oCommand.Parameters.AddWithValue("@Serie", Serie);
                oCommand.Parameters.AddWithValue("@Numero", Numero);
                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
