using EsavDoc.Validar.BD.Be.Factura;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaDetalle
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaDetalle oFacturaDetalle)
        {
            //OutIdDetalle = 0;
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaDetalle_Guardar", oConnection, transaction))
            {
                oCommand.CommandTimeout = 300;
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oFacturaDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFacturaDetalle.IdEmisor);
                if (oFacturaDetalle.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFacturaDetalle.serie);
                if (oFacturaDetalle.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFacturaDetalle.numero);
                //oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFacturaDetalle.IdFactura);
                //oCommand.Parameters.AddWithValue("@FDet_IdDetalle", oFacturaDetalle.IdDetalle).Direction = ParameterDirection.InputOutput;
                if (oFacturaDetalle.index != null) oCommand.Parameters.AddWithValue("@FDet_ID", oFacturaDetalle.index);
                if (oFacturaDetalle.cantidad != 0) oCommand.Parameters.AddWithValue("@FDet_InvoiceQuantity", oFacturaDetalle.cantidad);
                if (oFacturaDetalle.unidadMedida != null) oCommand.Parameters.AddWithValue("@FDet_InvoiceQuantity@UnitCode", oFacturaDetalle.unidadMedida);
                if (oFacturaDetalle.codigo != null) oCommand.Parameters.AddWithValue("@FDet_Item_SellersItemIdentification_ID", oFacturaDetalle.codigo);
                if (oFacturaDetalle.descripcion != null) oCommand.Parameters.AddWithValue("@FDet_Item_Description", oFacturaDetalle.descripcion);
                if (oFacturaDetalle.Item_CommodityClassification_ItemClassificationCode != null) oCommand.Parameters.AddWithValue("@FDet_Item_CommodityClassification_ItemClassificationCode", oFacturaDetalle.Item_CommodityClassification_ItemClassificationCode);
                if (oFacturaDetalle.Item_AdditionalItemProperty_Name != null) oCommand.Parameters.AddWithValue("@FDet_Item_AdditionalItemProperty_Name", oFacturaDetalle.Item_AdditionalItemProperty_Name);
                if (oFacturaDetalle.Item_AdditionalItemProperty_NameCode != null) oCommand.Parameters.AddWithValue("@FDet_Item_AdditionalItemProperty_NameCode", oFacturaDetalle.Item_AdditionalItemProperty_NameCode);
                if (oFacturaDetalle.Item_AdditionalItemProperty_Value != null) oCommand.Parameters.AddWithValue("@FDet_Item_AdditionalItemProperty_Value", oFacturaDetalle.Item_AdditionalItemProperty_Value);
                if (oFacturaDetalle.Item_AdditionalItemProperty_ValueQualifier != null) oCommand.Parameters.AddWithValue("@FDet_Item_AdditionalItemProperty_ValueQualifier", oFacturaDetalle.Item_AdditionalItemProperty_ValueQualifier);
                if (oFacturaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_StartDate != DateTime.MinValue) oCommand.Parameters.AddWithValue("@FDet_Item_AdditionalItemProperty_UsabilityPeriod_StartDate", oFacturaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_StartDate);
                if (oFacturaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_EndDate != DateTime.MinValue) oCommand.Parameters.AddWithValue("@FDet_Item_AdditionalItemProperty_UsabilityPeriod_EndDate", oFacturaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_EndDate);
                if (oFacturaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_DurationMeasure != 0) oCommand.Parameters.AddWithValue("@FDet_Item_AdditionalItemProperty_UsabilityPeriod_DurationMeasure", oFacturaDetalle.Item_AdditionalItemProperty_UsabilityPeriod_DurationMeasure);
                if (oFacturaDetalle.valorUnitario != 0) oCommand.Parameters.AddWithValue("@FDet_Price_PriceAmount", oFacturaDetalle.valorUnitario);
                if (oFacturaDetalle.Price_PriceAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FDet_Price_PriceAmount@CurrencyID", oFacturaDetalle.Price_PriceAmount_CurrencyID);
                if (oFacturaDetalle.precioUnitario != 0) oCommand.Parameters.AddWithValue("@FDet_PricingReference_AlternativeConditionPrice_PriceAmount", oFacturaDetalle.precioUnitario);
                if (oFacturaDetalle.PricingReference_AlternativeConditionPrice_PriceAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FDet_PricingReference_AlternativeConditionPrice_PriceAmount@CurrencyID", oFacturaDetalle.PricingReference_AlternativeConditionPrice_PriceAmount_CurrencyID);
                if (oFacturaDetalle.codigoPrecioUnitario != null) oCommand.Parameters.AddWithValue("@FDet_PricingReference_AlternativeConditionPrice_PriceTypeCode", oFacturaDetalle.codigoPrecioUnitario);
                if (oFacturaDetalle.baseImponible != 0) oCommand.Parameters.AddWithValue("@FDet_LineExtensionAmount", oFacturaDetalle.baseImponible);
                if (oFacturaDetalle.LineExtensionAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@FDet_LineExtensionAmount@CurrencyID", oFacturaDetalle.LineExtensionAmount_CurrencyID);
                oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_ChargeIndicator_Descuento", oFacturaDetalle.AllowanceCharge_ChargeIndicator_Descuento);
                if (oFacturaDetalle.codigoMotivoDescuento != null) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_AllowanceChargeReasonCode_Descuento", oFacturaDetalle.codigoMotivoDescuento);
                if (oFacturaDetalle.porcentajedescuento != 0) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_MultiplierFactorNumeric_Descuento", oFacturaDetalle.porcentajedescuento);
                if (oFacturaDetalle.descuento != 0) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_Amount_Descuento", oFacturaDetalle.descuento);
                if (oFacturaDetalle.AllowanceCharge_Amount_CurrencyID_Descuento != null) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_Amount@CurrencyID_Descuento", oFacturaDetalle.AllowanceCharge_Amount_CurrencyID_Descuento);
                if (oFacturaDetalle.baseDescuentoDetalle != 0) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_BaseAmount_Descuento", oFacturaDetalle.baseDescuentoDetalle);
                if (oFacturaDetalle.AllowanceCharge_BaseAmount_CurrencyID_Descuento != null) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_BaseAmount@CurrencyID_Descuento", oFacturaDetalle.AllowanceCharge_BaseAmount_CurrencyID_Descuento);
                oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_ChargeIndicator_OtroCargo", oFacturaDetalle.AllowanceCharge_ChargeIndicator_OtroCargo);
                if (oFacturaDetalle.codigoMotivoOtrosCargosDetalle != null) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_AllowanceChargeReasonCode_OtroCargo", oFacturaDetalle.codigoMotivoOtrosCargosDetalle);
                if (oFacturaDetalle.otrosCargosDetalle != 0) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_MultiplierFactorNumeric_OtroCargo", oFacturaDetalle.otrosCargosDetalle);
                if (oFacturaDetalle.pctOtrosCargosDetalle != 0) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_Amount_OtroCargo", oFacturaDetalle.pctOtrosCargosDetalle);
                if (oFacturaDetalle.AllowanceCharge_Amount_CurrencyID_OtroCargo != null) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_Amount@CurrencyID_OtroCargo", oFacturaDetalle.AllowanceCharge_Amount_CurrencyID_OtroCargo);
                if (oFacturaDetalle.baseOtrosCargosDetalle != 0) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_BaseAmount_OtroCargo", oFacturaDetalle.baseOtrosCargosDetalle);
                if (oFacturaDetalle.AllowanceCharge_BaseAmount_CurrencyID_OtroCargo != null) oCommand.Parameters.AddWithValue("@FDet_AllowanceCharge_BaseAmount@CurrencyID_OtroCargo", oFacturaDetalle.AllowanceCharge_BaseAmount_CurrencyID_OtroCargo);
                if (oFacturaDetalle.cantidadICBPER > 0) oCommand.Parameters.AddWithValue("@FDet_CantidadICBPER", oFacturaDetalle.cantidadICBPER);
                if (oFacturaDetalle.perUnitICBPER > 0) oCommand.Parameters.AddWithValue("@FDet_PreUnitICBPER", oFacturaDetalle.perUnitICBPER);
                if (oFacturaDetalle.montoICBPER > 0) oCommand.Parameters.AddWithValue("@FDet_MontoICBPER", oFacturaDetalle.montoICBPER);
                //oCommand.Parameters.AddWithValue("@FDet_Cat65", oFacturaDetalle.unidadMedida65);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas != -1)
                {
                    //OutIdDetalle = int.Parse(oCommand.Parameters["@FDet_IdDetalle"].Value.ToString());
                }
                else
                {
                    TransaccionCorrecta = false;
                }
            }
            return TransaccionCorrecta;
        }
    }
}
