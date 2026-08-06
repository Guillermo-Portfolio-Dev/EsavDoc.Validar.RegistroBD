using EsavDoc.Validar.BD.Be.Boleta;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoletaDetalle
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction sqlTransaction, beBoletaDetalle oBoletaDetalle)
        {
            //OutIdDetalle = 0;
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaDetalle_Guardar", oConnection, sqlTransaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oBoletaDetalle.accion);
                if (oBoletaDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoletaDetalle.IdEmisor);
                if (oBoletaDetalle.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoletaDetalle.serie);
                if (oBoletaDetalle.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoletaDetalle.numero);
                if (oBoletaDetalle.index != null) oCommand.Parameters.AddWithValue("@BDet_ID", oBoletaDetalle.index);
                if (oBoletaDetalle.cantidad != 0) oCommand.Parameters.AddWithValue("@BDet_InvoiceQuantity", oBoletaDetalle.cantidad);
                if (oBoletaDetalle.unidadMedida != null) oCommand.Parameters.AddWithValue("@BDet_InvoiceQuantity@UnitCode", oBoletaDetalle.unidadMedida);
                if (oBoletaDetalle.codigo != null) oCommand.Parameters.AddWithValue("@BDet_Item_SellersItemIdentification_ID", oBoletaDetalle.codigo);
                if (oBoletaDetalle.descripcion != null) oCommand.Parameters.AddWithValue("@BDet_Item_Description", oBoletaDetalle.descripcion);
                if (oBoletaDetalle.Item_CommodityClassification_ItemClassificationCode != null) oCommand.Parameters.AddWithValue("@BDet_Item_CommodityClassification_ItemClassificationCode", oBoletaDetalle.Item_CommodityClassification_ItemClassificationCode);
                if (oBoletaDetalle.Item_AdditionalItemProperty_Name != null) oCommand.Parameters.AddWithValue("@BDet_Item_AdditionalItemProperty_Name", oBoletaDetalle.Item_AdditionalItemProperty_Name);
                if (oBoletaDetalle.Item_AdditionalItemProperty_NameCode != null) oCommand.Parameters.AddWithValue("@BDet_Item_AdditionalItemProperty_NameCode", oBoletaDetalle.Item_AdditionalItemProperty_NameCode);
                if (oBoletaDetalle.Item_AdditionalItemProperty_Value != null) oCommand.Parameters.AddWithValue("@BDet_Item_AdditionalItemProperty_Value", oBoletaDetalle.Item_AdditionalItemProperty_Value);
                if (oBoletaDetalle.Item_AdditionalItemProperty_ValueQualifier != null) oCommand.Parameters.AddWithValue("@BDet_Item_AdditionalItemProperty_ValueQualifier", oBoletaDetalle.Item_AdditionalItemProperty_ValueQualifier);
                //if (oBoletaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_StartDate != DateTime.MinValue) oCommand.Parameters.AddWithValue("@BDet_Item_AdditionalItemProperty_UsabilityPeriod_StartDate", oBoletaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_StartDate);
                //if (oBoletaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_EndDate != DateTime.MinValue) oCommand.Parameters.AddWithValue("@BDet_Item_AdditionalItemProperty_UsabilityPeriod_EndDate", oBoletaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_EndDate);
                if (oBoletaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_DurationMeasure != 0) oCommand.Parameters.AddWithValue("@BDet_Item_AdditionalItemProperty_UsabilityPeriod_DurationMeasure", oBoletaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_DurationMeasure);
                if (oBoletaDetalle.valorUnitario != 0) oCommand.Parameters.AddWithValue("@BDet_Price_PriceAmount", oBoletaDetalle.valorUnitario);
                if (oBoletaDetalle.Price_PriceAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BDet_Price_PriceAmount@CurrencyID", oBoletaDetalle.Price_PriceAmount_CurrencyID);
                if (oBoletaDetalle.precioUnitario != 0) oCommand.Parameters.AddWithValue("@BDet_PricingReference_AlternativeConditionPrice_PriceAmount", oBoletaDetalle.precioUnitario);
                if (oBoletaDetalle.PricingReference_AlternativeConditionPrice_PriceAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BDet_PricingReference_AlternativeConditionPrice_PriceAmount@CurrencyID", oBoletaDetalle.PricingReference_AlternativeConditionPrice_PriceAmount_CurrencyID);
                if (oBoletaDetalle.codigoPrecioUnitario != null) oCommand.Parameters.AddWithValue("@BDet_PricingReference_AlternativeConditionPrice_PriceTypeCode", oBoletaDetalle.codigoPrecioUnitario);
                if (oBoletaDetalle.baseImponible != 0) oCommand.Parameters.AddWithValue("@BDet_LineExtensionAmount", oBoletaDetalle.baseImponible);
                if (oBoletaDetalle.LineExtensionAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@BDet_LineExtensionAmount@CurrencyID", oBoletaDetalle.LineExtensionAmount_CurrencyID);
                oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_ChargeIndicator_Descuento", oBoletaDetalle.AllowanceCharge_ChargeIndicator_Descuento);
                if (oBoletaDetalle.codigoMotivoDescuento != null) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_AllowanceChargeReasonCode_Descuento", oBoletaDetalle.codigoMotivoDescuento);
                if (oBoletaDetalle.descuento != 0) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_MultiplierFactorNumeric_Descuento", oBoletaDetalle.descuento);
                if (oBoletaDetalle.porcentajedescuento != 0) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_Amount_Descuento", oBoletaDetalle.porcentajedescuento);
                if (oBoletaDetalle.AllowanceCharge_Amount_CurrencyID_Descuento != null) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_Amount@CurrencyID_Descuento", oBoletaDetalle.AllowanceCharge_Amount_CurrencyID_Descuento);
                if (oBoletaDetalle.baseDescuentoDetalle != 0) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_BaseAmount_Descuento", oBoletaDetalle.baseDescuentoDetalle);
                if (oBoletaDetalle.AllowanceCharge_BaseAmount_CurrencyID_Descuento != null) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_BaseAmount@CurrencyID_Descuento", oBoletaDetalle.AllowanceCharge_BaseAmount_CurrencyID_Descuento);
                oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_ChargeIndicator_OtroCargo", oBoletaDetalle.AllowanceCharge_ChargeIndicator_OtroCargo);
                if (oBoletaDetalle.codigoMotivoOtrosCargosDetalle != null) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_AllowanceChargeReasonCode_OtroCargo", oBoletaDetalle.codigoMotivoOtrosCargosDetalle);
                if (oBoletaDetalle.otrosCargosDetalle != 0) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_MultiplierFactorNumeric_OtroCargo", oBoletaDetalle.otrosCargosDetalle);
                if (oBoletaDetalle.pctOtrosCargosDetalle != 0) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_Amount_OtroCargo", oBoletaDetalle.pctOtrosCargosDetalle);
                if (oBoletaDetalle.AllowanceCharge_Amount_CurrencyID_OtroCargo != null) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_Amount@CurrencyID_OtroCargo", oBoletaDetalle.AllowanceCharge_Amount_CurrencyID_OtroCargo);
                if (oBoletaDetalle.baseOtrosCargosDetalle != 0) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_BaseAmount_OtroCargo", oBoletaDetalle.baseOtrosCargosDetalle);
                if (oBoletaDetalle.AllowanceCharge_BaseAmount_CurrencyID_OtroCargo != null) oCommand.Parameters.AddWithValue("@BDet_AllowanceCharge_BaseAmount@CurrencyID_OtroCargo", oBoletaDetalle.AllowanceCharge_BaseAmount_CurrencyID_OtroCargo);
                if (oBoletaDetalle.cantidadICBPER > 0) oCommand.Parameters.AddWithValue("@BDet_CantidadICBPER", oBoletaDetalle.cantidadICBPER);
                if (oBoletaDetalle.perUnitICBPER > 0) oCommand.Parameters.AddWithValue("@BDet_PreUnitICBPER", oBoletaDetalle.perUnitICBPER);
                if (oBoletaDetalle.montoICBPER > 0) oCommand.Parameters.AddWithValue("@BDet_MontoICBPER", oBoletaDetalle.montoICBPER);
                //oCommand.Parameters.AddWithValue("@BDet_Cat65", oBoletaDetalle.unidadMedida65);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
