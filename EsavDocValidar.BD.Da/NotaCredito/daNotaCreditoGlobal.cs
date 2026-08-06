using EsavDoc.Validar.BD.Be.NotaCredito;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.NotaCredito
{
    public class daNotaCreditoGlobal
    {
        public bool Guardar(SqlConnection oConnection, beNotaCreditoGlobal oNotaCredito)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoCargosYDescuentosGlobales_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oNotaCredito.IdEmisor != null) oCommand.Parameters.AddWithValue("@NCre_idEmisor", oNotaCredito.IdEmisor);
                if (oNotaCredito.Serie != null) oCommand.Parameters.AddWithValue("@NCre_Serie", oNotaCredito.Serie);
                if (oNotaCredito.Numero != null) oCommand.Parameters.AddWithValue("@NCre_Numero", oNotaCredito.Numero);
                oCommand.Parameters.AddWithValue("@NCre_AllowanceCharge_ChargeIndicator", oNotaCredito.ChargeIndicator);
                if (oNotaCredito.AllowanceChargeReason != null) oCommand.Parameters.AddWithValue("@NCre_AllowanceCharge_AllowanceChargeReasonCode", oNotaCredito.AllowanceChargeReason);
                if (oNotaCredito.MultiplierFactor != 0) oCommand.Parameters.AddWithValue("@NCre_AllowanceCharge_MultiplierFactorNumeric", oNotaCredito.MultiplierFactor);
                if (oNotaCredito.Amount != 0) oCommand.Parameters.AddWithValue("@NCre_AllowanceCharge_Amount", oNotaCredito.Amount);
                if (oNotaCredito.AmountCurrency != null) oCommand.Parameters.AddWithValue("@NCre_AllowanceCharge_Amount@CurrencyID", oNotaCredito.AmountCurrency);
                if (oNotaCredito.BaseAmount != 0) oCommand.Parameters.AddWithValue("@NCre_AllowanceCharge_BaseAmount", oNotaCredito.BaseAmount);
                if (oNotaCredito.BaseAmountCurrency != null) oCommand.Parameters.AddWithValue("@NCre_AllowanceCharge_BaseAmount@CurrencyID", oNotaCredito.BaseAmountCurrency);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
