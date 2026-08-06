using EsavDoc.Validar.BD.Be.Factura;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaDetalleTotal
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaDetalleTotal oFacturaDetalleTotal)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaDetalleTotal_Guardar", oConnection, transaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFacturaDetalleTotal.Accion);
                if (oFacturaDetalleTotal.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFacturaDetalleTotal.IdEmisor);
                if (oFacturaDetalleTotal.Serie != null) oCommand.Parameters.AddWithValue("@Serie", oFacturaDetalleTotal.Serie);
                if (oFacturaDetalleTotal.Numero != null) oCommand.Parameters.AddWithValue("@Numero", oFacturaDetalleTotal.Numero);
                //if (oFacturaDetalleTotal.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFacturaDetalleTotal.IdFactura);
                //if (oFacturaDetalleTotal.IdDetalle != 0) oCommand.Parameters.AddWithValue("@FDet_IdDetalle", oFacturaDetalleTotal.IdDetalle);
                //if (oFacturaDetalleTotal.IdTotal != 0) oCommand.Parameters.AddWithValue("@FDTo_IdTotal", oFacturaDetalleTotal.IdTotal);
                if (oFacturaDetalleTotal.Index != null) oCommand.Parameters.AddWithValue("@FDet_ID", oFacturaDetalleTotal.Index);
                if (oFacturaDetalleTotal.Tipo != null) oCommand.Parameters.AddWithValue("@FDTo_Tipo", oFacturaDetalleTotal.Tipo);
                if (oFacturaDetalleTotal.ID != null) oCommand.Parameters.AddWithValue("@FDTo_ID", oFacturaDetalleTotal.ID);
                if (oFacturaDetalleTotal.Name != null) oCommand.Parameters.AddWithValue("@FDTo_Name", oFacturaDetalleTotal.Name);
                if (oFacturaDetalleTotal.TaxTypeCode != null) oCommand.Parameters.AddWithValue("@FDTo_TaxTypeCode", oFacturaDetalleTotal.TaxTypeCode);
                if (oFacturaDetalleTotal.Porcentaje != 0) oCommand.Parameters.AddWithValue("@FDTo_Porcentaje", oFacturaDetalleTotal.Porcentaje);
                if (oFacturaDetalleTotal.Amount != 0) oCommand.Parameters.AddWithValue("@FDTo_Amount", oFacturaDetalleTotal.Amount);
                if (oFacturaDetalleTotal.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FDTo_Amount@CurrencyID", oFacturaDetalleTotal.Amount_CurrencyID);
                if (oFacturaDetalleTotal.TypeCode != null) oCommand.Parameters.AddWithValue("@FDTo_TypeCode", oFacturaDetalleTotal.TypeCode);
                if (oFacturaDetalleTotal.SubID != null) oCommand.Parameters.AddWithValue("@FDTo_SubID", oFacturaDetalleTotal.SubID);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
