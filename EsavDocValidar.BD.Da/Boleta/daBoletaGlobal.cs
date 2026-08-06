using EsavDoc.Validar.BD.Be.Boleta;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoletaGlobal
    {
        public bool Guardar(SqlConnection oConnection,SqlTransaction sqlTransaction, beBoletaGlobal oBoleta)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaCargosYDescuentosGlobales_Guardar", oConnection, sqlTransaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oBoleta.IdEmisor != null) oCommand.Parameters.AddWithValue("@Bole_idEmisor", oBoleta.IdEmisor);
                if (oBoleta.Serie != null) oCommand.Parameters.AddWithValue("@Bole_Serie", oBoleta.Serie);
                if (oBoleta.Numero != null) oCommand.Parameters.AddWithValue("@Bole_Numero", oBoleta.Numero);
                oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_ChargeIndicator", oBoleta.ChargeIndicator);
                if (oBoleta.AllowanceChargeReason != null) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_AllowanceChargeReasonCode", oBoleta.AllowanceChargeReason);
                if (oBoleta.MultiplierFactor != 0) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_MultiplierFactorNumeric", oBoleta.MultiplierFactor);
                if (oBoleta.Amount != 0) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_Amount", oBoleta.Amount);
                if (oBoleta.AmountCurrency != null) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_Amount@CurrencyID", oBoleta.AmountCurrency);
                if (oBoleta.BaseAmount != 0) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_BaseAmount", oBoleta.BaseAmount);
                if (oBoleta.BaseAmountCurrency != null) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_BaseAmount@CurrencyID", oBoleta.BaseAmountCurrency);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
