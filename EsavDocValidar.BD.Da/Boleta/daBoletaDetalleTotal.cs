using EsavDoc.Validar.BD.Be.Boleta;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoletaDetalleTotal
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction sqlTransaction, beBoletaDetalleTotal oBoletaDetalleTotal)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaDetalleTotal_Guardar", oConnection, sqlTransaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oBoletaDetalleTotal.Accion);
                if (oBoletaDetalleTotal.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoletaDetalleTotal.IdEmisor);
                if (oBoletaDetalleTotal.Serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoletaDetalleTotal.Serie);
                if (oBoletaDetalleTotal.Numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoletaDetalleTotal.Numero);
                if (oBoletaDetalleTotal.Index != null) oCommand.Parameters.AddWithValue("@BDet_ID", oBoletaDetalleTotal.Index);
                if (oBoletaDetalleTotal.Tipo != null) oCommand.Parameters.AddWithValue("@BDTo_Tipo", oBoletaDetalleTotal.Tipo);
                if (oBoletaDetalleTotal.ID != null) oCommand.Parameters.AddWithValue("@BDTo_ID", oBoletaDetalleTotal.ID);
                if (oBoletaDetalleTotal.Name != null) oCommand.Parameters.AddWithValue("@BDTo_Name", oBoletaDetalleTotal.Name);
                if (oBoletaDetalleTotal.TaxTypeCode != null) oCommand.Parameters.AddWithValue("@BDTo_TaxTypeCode", oBoletaDetalleTotal.TaxTypeCode);
                if (oBoletaDetalleTotal.Porcentaje != 0) oCommand.Parameters.AddWithValue("@BDTo_Porcentaje", oBoletaDetalleTotal.Porcentaje);
                if (oBoletaDetalleTotal.Amount != 0) oCommand.Parameters.AddWithValue("@BDTo_Amount", oBoletaDetalleTotal.Amount);
                if (oBoletaDetalleTotal.Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BDTo_Amount@CurrencyID", oBoletaDetalleTotal.Amount_CurrencyID);
                if (oBoletaDetalleTotal.TypeCode != null) oCommand.Parameters.AddWithValue("@BDTo_TypeCode", oBoletaDetalleTotal.TypeCode);
                if (oBoletaDetalleTotal.SubID != null) oCommand.Parameters.AddWithValue("@BDTo_SubID", oBoletaDetalleTotal.SubID);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
