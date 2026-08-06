using EsavDoc.Validar.BD.Be.Factura;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaGlobal
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaGlobal oFactura)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaCargosYDescuentosGlobales_Guardar", oConnection, transaction))
            {             
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oFactura.IdEmisor != null) oCommand.Parameters.AddWithValue("@Fact_idEmisor", oFactura.IdEmisor);
                if (oFactura.Serie != null) oCommand.Parameters.AddWithValue("@Fact_Serie", oFactura.Serie);
                if (oFactura.Numero != null) oCommand.Parameters.AddWithValue("@Fact_Numero", oFactura.Numero);
                oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_ChargeIndicator", oFactura.ChargeIndicator);
                if (oFactura.AllowanceChargeReason != null) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_AllowanceChargeReasonCode", oFactura.AllowanceChargeReason);
                if (oFactura.MultiplierFactor != 0) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_MultiplierFactorNumeric", oFactura.MultiplierFactor);
                if (oFactura.Amount != 0) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_Amount", oFactura.Amount);
                if (oFactura.AmountCurrency != null) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_Amount@CurrencyID", oFactura.AmountCurrency);
                if (oFactura.BaseAmount != 0) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_BaseAmount", oFactura.BaseAmount);
                if (oFactura.BaseAmountCurrency != null) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_BaseAmount@CurrencyID", oFactura.BaseAmountCurrency);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
