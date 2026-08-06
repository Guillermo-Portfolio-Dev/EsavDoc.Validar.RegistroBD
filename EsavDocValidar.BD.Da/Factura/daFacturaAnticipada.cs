using EsavDoc.Validar.BD.Be.Factura;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaAnticipada
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaAnticipada oFactura)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaDocumentoAnticipado_Guardar", oConnection, transaction))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                if (oFactura.rucEmisor != null) oCommand.Parameters.AddWithValue("@Fact_IdEmisor", oFactura.rucEmisor);
                if (oFactura.tipoDocCliente != null) oCommand.Parameters.AddWithValue("@FDAn_TipoDocCliente", oFactura.tipoDocCliente);
                if (oFactura.docCliente != null) oCommand.Parameters.AddWithValue("@FDAn_DocCliente", oFactura.docCliente);
                if (oFactura.nombreCliente != null) oCommand.Parameters.AddWithValue("@FDAn_NombreCliente", oFactura.nombreCliente);
                if (oFactura.serie != null) oCommand.Parameters.AddWithValue("@Fact_Serie", oFactura.serie);
                if (oFactura.numero != null) oCommand.Parameters.AddWithValue("@Fact_Numero", oFactura.numero);
                if (oFactura.identificadorPago != null) oCommand.Parameters.AddWithValue("@FDAn_IdentPago", oFactura.identificadorPago);
                if (oFactura.gravadoAnticipo != 0) oCommand.Parameters.AddWithValue("@FDAn_Gravado", oFactura.gravadoAnticipo);
                if (oFactura.exoneradoAnticipo != 0) oCommand.Parameters.AddWithValue("@FDAn_Exonerado", oFactura.exoneradoAnticipo);
                if (oFactura.inafectoAnticipo != 0) oCommand.Parameters.AddWithValue("@FDAn_Inafecto", oFactura.inafectoAnticipo);
                if (oFactura.iscAnticipo != 0) oCommand.Parameters.AddWithValue("@FDAn_ISC", oFactura.iscAnticipo);
                if (oFactura.igvAnticipo != 0) oCommand.Parameters.AddWithValue("@FDAn_IGV", oFactura.igvAnticipo);
                if (oFactura.montoAnticipado != 0) oCommand.Parameters.AddWithValue("@FDAn_MontoAnticipado", oFactura.montoAnticipado);
                if (oFactura.moneda != null) oCommand.Parameters.AddWithValue("@FDAn_MonedaAnticipado", oFactura.moneda);
                //if (oFactura.fechaPago != rngMax.ToString("dd-MM-yyyy HH:mm:ss")) oCommand.Parameters.AddWithValue("@FDAn_FechaPago", oFactura.fechaPago);
                oFactura.fechaPago = Convert.ToDateTime(oFactura.fechaPago).ToString("yyyy-MM-dd");
                if (oFactura.fechaPago != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fecha = DateTime.ParseExact(oFactura.fechaPago, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@FDAn_FechaPago", fecha);
                }
                oCommand.Parameters.AddWithValue("@Externo", oFactura.externo);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
        public bool ActualizarMontoFacturaAnticipo(SqlConnection oConnection, SqlTransaction transaction, decimal MontoConsumo, string IdEmisor, string Tipo, string Serie, int Numero)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspServicio_Anticipo_ActualizarMontoPendiente", oConnection, transaction))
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
