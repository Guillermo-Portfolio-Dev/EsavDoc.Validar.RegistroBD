using EsavDoc.Validar.BD.Be.Factura;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFactura
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFactura oFactura)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_Factura_Guardar", oConnection, transaction))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFactura.accion);
                oCommand.Parameters.AddWithValue("@Fact_UBLVersionID", oFactura.vUbl);
                oCommand.Parameters.AddWithValue("@Fact_CustomizationID", oFactura.vCustomID);
                if (oFactura.idTipoFactura != null) oCommand.Parameters.AddWithValue("@Fact_ProfileID", oFactura.idTipoFactura);
                if (oFactura.IdSucursal != null) oCommand.Parameters.AddWithValue("@Sucu_IdSucursal", oFactura.IdSucursal);
                oCommand.Parameters.AddWithValue("@Fact_ID@Serie", oFactura.serie);
                if (oFactura.numero != 0) oCommand.Parameters.AddWithValue("@Fact_ID@Numero", oFactura.numero);
                if (oFactura.fechaEmision != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaEmision = DateTime.ParseExact(oFactura.fechaEmision + ' ' + oFactura.horaEmision, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@Fact_IssueDate", fechaEmision);
                }
                if (!string.IsNullOrEmpty(oFactura.fechaVencimiento) && oFactura.fechaVencimiento != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaVencimiento = DateTime.ParseExact(oFactura.fechaVencimiento, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@Fact_DueDate", fechaVencimiento);
                }
                if (oFactura.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Fact_InvoiceTypeCode", oFactura.tipoDocEmision);
                if (oFactura.Note != null) oCommand.Parameters.AddWithValue("@Fact_Note", oFactura.Note);
                if (oFactura.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Fact_DocumentCurrencyCode", oFactura.tipoMoneda);
                if (oFactura.LineCountNumeric != 0) oCommand.Parameters.AddWithValue("@Fact_LineCountNumeric", oFactura.LineCountNumeric);
                if (oFactura.OrderReference_ID != null) oCommand.Parameters.AddWithValue("@Fact_OrderReference_ID", oFactura.OrderReference_ID);
                if (oFactura.razonsocialEmisor != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PartyName_Name", oFactura.razonsocialEmisor);
                if (oFactura.razonsocialEmisor != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PartyTaxScheme_RegistrationName", oFactura.razonsocialEmisor);
                if (oFactura.rucEmisor != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PartyTaxScheme_CompanyID", oFactura.rucEmisor);
                if (oFactura.tipoDocEmisor != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PartyTaxScheme_CompanyID@SchemeID", oFactura.tipoDocEmisor);
                if (oFactura.sucursalEmisor.codLocalSunat != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PartyTaxScheme_RegistrationAddess_AddressTypeCode", oFactura.sucursalEmisor.codLocalSunat);
                if (oFactura.sucursalEmisor.ubigeo != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PostalAddress_ID", oFactura.sucursalEmisor.ubigeo);
                if (oFactura.sucursalEmisor.direccionSucursal != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PostalAddress_StreetName", oFactura.sucursalEmisor.direccionSucursal);
                if (oFactura.AccountingSupplierParty_Party_PostalAddress_CitySubdivisionName != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PostalAddress_CitySubdivisionName", oFactura.AccountingSupplierParty_Party_PostalAddress_CitySubdivisionName);
                if (oFactura.sucursalEmisor.departamento != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PostalAddress_CityName", oFactura.sucursalEmisor.departamento);
                if (oFactura.sucursalEmisor.provincia != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PostalAddress_CountrySubentity", oFactura.sucursalEmisor.provincia);
                if (oFactura.sucursalEmisor.distrito != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PostalAddress_District", oFactura.sucursalEmisor.distrito);
                if (oFactura.AccountingSupplierParty_Party_PostalAddress_Country_IdentificationCode != null) oCommand.Parameters.AddWithValue("@Fact_AccountingSupplierParty_Party_PostalAddress_Country_IdentificationCode", oFactura.AccountingSupplierParty_Party_PostalAddress_Country_IdentificationCode);
                if (oFactura.razonSocial != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PartyName_Name", oFactura.razonSocial);
                if (oFactura.razonSocial != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PartyTaxScheme_RegistrationName", oFactura.razonSocial);
                if (oFactura.docIdentidad != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PartyTaxScheme_CompanyID", oFactura.docIdentidad);
                if (oFactura.tipoDocumento != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PartyTaxScheme_CompanyID@SchemeID", oFactura.tipoDocumento);
                if (oFactura.AccountingCustomerParty_Party_PartyTaxScheme_RegistrationAddess_AddressTypeCode != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PartyTaxScheme_RegistrationAddess_AddressTypeCode", oFactura.AccountingCustomerParty_Party_PartyTaxScheme_RegistrationAddess_AddressTypeCode);
                if (oFactura.ubigeo != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PostalAddress_ID", oFactura.ubigeo);
                if (oFactura.direccion != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PostalAddress_StreetName", oFactura.direccion);
                if (oFactura.AccountingCustomerParty_Party_PostalAddress_CitySubdivisionName != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PostalAddress_CitySubdivisionName", oFactura.AccountingCustomerParty_Party_PostalAddress_CitySubdivisionName);
                if (oFactura.departamento != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PostalAddress_CityName", oFactura.departamento);
                if (oFactura.provincia != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PostalAddress_CountrySubentity", oFactura.provincia);
                if (oFactura.distrito != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PostalAddress_District", oFactura.distrito);
                if (oFactura.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Fact_AccountingCustomerParty_Party_PostalAddress_Country_IdentificationCode", oFactura.tipoMoneda);
                oCommand.Parameters.AddWithValue("@Fact_TieneAsociado", oFactura.tieneAsociado);
                if (oFactura.tipoDocumentoAsociado != null) oCommand.Parameters.AddWithValue("@Ca06_IdAsociado", oFactura.tipoDocumentoAsociado);
                if (oFactura.docIdentidadAsociado != null) oCommand.Parameters.AddWithValue("@Fact_NroDocumentoIdentidadAsociado", oFactura.docIdentidadAsociado);
                if (oFactura.razonSocialAsociado != null) oCommand.Parameters.AddWithValue("@Fact_RazonSocialAsociado", oFactura.razonSocialAsociado);
                if (oFactura.cuentaDetraccion != null) oCommand.Parameters.AddWithValue("@Fact_PaymentMeans_PayeeFinancialAccount_ID", oFactura.cuentaDetraccion);
                if (oFactura.codBbSsDetraccion != null) oCommand.Parameters.AddWithValue("@Fact_PaymentTerms_ID", oFactura.codBbSsDetraccion);
                if (oFactura.porcentajeDetraccion != 0) oCommand.Parameters.AddWithValue("@Fact_PaymentTerms_PaymentPercent", oFactura.porcentajeDetraccion);
                if (oFactura.montoDetraccion != 0) oCommand.Parameters.AddWithValue("@Fact_PaymentTerms_Amount", oFactura.montoDetraccion);
                if (oFactura.PrepaidPayment_ID != null) oCommand.Parameters.AddWithValue("@Fact_PrepaidPayment_ID", oFactura.PrepaidPayment_ID);
                if (oFactura.PrepaidPayment_ID_SchemeID != null) oCommand.Parameters.AddWithValue("@Fact_PrepaidPayment_ID@SchemeID", oFactura.PrepaidPayment_ID_SchemeID);
                if (oFactura.PrepaidPayment_PaidAmount != 0) oCommand.Parameters.AddWithValue("@Fact_PrepaidPayment_PaidAmount", oFactura.PrepaidPayment_PaidAmount);
                if (oFactura.PrepaidPayment_PaidAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Fact_PrepaidPayment_PaidAmount@CurrencyID", oFactura.PrepaidPayment_PaidAmount_CurrencyID);
                if (oFactura.PrepaidPayment_InstructionID != null) oCommand.Parameters.AddWithValue("@Fact_PrepaidPayment_InstructionID", oFactura.PrepaidPayment_InstructionID);
                if (oFactura.PrepaidPayment_InstructionID_SchemeID != null) oCommand.Parameters.AddWithValue("@Fact_PrepaidPayment_InstructionID@SchemeID", oFactura.PrepaidPayment_InstructionID_SchemeID);
                oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_ChargeIndicator", oFactura.AllowanceCharge_ChargeIndicator);
                if (oFactura.AllowanceCharge_AllowanceChargeReasonCode != null) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_AllowanceChargeReasonCode", oFactura.AllowanceCharge_AllowanceChargeReasonCode);
                if (oFactura.AllowanceCharge_MultiplierFactorNumeric != 0) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_MultiplierFactorNumeric", oFactura.AllowanceCharge_MultiplierFactorNumeric);
                if (oFactura.AllowanceCharge_Amount != 0) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_Amount", oFactura.AllowanceCharge_Amount);
                if (oFactura.AllowanceCharge_Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_Amount@CurrencyID", oFactura.AllowanceCharge_Amount_CurrencyID);
                if (oFactura.AllowanceCharge_BaseAmount != 0) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_BaseAmount", oFactura.AllowanceCharge_BaseAmount);
                if (oFactura.AllowanceCharge_BaseAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Fact_AllowanceCharge_BaseAmount@CurrencyID", oFactura.AllowanceCharge_BaseAmount_CurrencyID);
                if (oFactura.LegalMonetaryTotal_LineExtensionAmount != 0) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_LineExtensionAmount", oFactura.LegalMonetaryTotal_LineExtensionAmount);
                if (oFactura.LegalMonetaryTotal_LineExtensionAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_LineExtensionAmount@CurrencyID", oFactura.LegalMonetaryTotal_LineExtensionAmount_CurrencyID);
                if (oFactura.LegalMonetaryTotal_TaxInclusiveAmount != 0) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_TaxInclusiveAmount", oFactura.LegalMonetaryTotal_TaxInclusiveAmount);
                if (oFactura.LegalMonetaryTotal_TaxInclusiveAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_TaxInclusiveAmount@CurrencyID", oFactura.LegalMonetaryTotal_TaxInclusiveAmount_CurrencyID);
                if (oFactura.LegalMonetaryTotal_AllowanceTotalAmount != 0) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_AllowanceTotalAmount", oFactura.LegalMonetaryTotal_AllowanceTotalAmount);
                if (oFactura.LegalMonetaryTotal_AllowanceTotalAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_AllowanceTotalAmount@CurrencyID", oFactura.LegalMonetaryTotal_AllowanceTotalAmount_CurrencyID);
                if (oFactura.LegalMonetaryTotal_ChargeTotalAmount != 0) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_ChargeTotalAmount", oFactura.LegalMonetaryTotal_ChargeTotalAmount);
                if (oFactura.LegalMonetaryTotal_ChargeTotalAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_ChargeTotalAmount@CurrencyID", oFactura.LegalMonetaryTotal_ChargeTotalAmount_CurrencyID);
                if (oFactura.LegalMonetaryTotal_PrepaidAmount != 0) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_PrepaidAmount", oFactura.LegalMonetaryTotal_PrepaidAmount);
                if (oFactura.LegalMonetaryTotal_PrepaidAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_PrepaidAmount@CurrencyID", oFactura.LegalMonetaryTotal_PrepaidAmount_CurrencyID);
                if (oFactura.LegalMonetaryTotal_PayableAmount != 0) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_PayableAmount", oFactura.LegalMonetaryTotal_PayableAmount);
                if (oFactura.LegalMonetaryTotal_PayableAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Fact_LegalMonetaryTotal_PayableAmount@CurrencyID", oFactura.LegalMonetaryTotal_PayableAmount_CurrencyID);
                if (oFactura.anticipo) oCommand.Parameters.AddWithValue("@Fact_Anticipo", oFactura.anticipo);
                if (oFactura.BaseImponible != 0) oCommand.Parameters.AddWithValue("@Fact_BaseImponible", oFactura.BaseImponible);
                if (oFactura.ImporteTotalReferencia != 0) oCommand.Parameters.AddWithValue("@Fact_ImporteTotalReferencia", oFactura.ImporteTotalReferencia);
                if (oFactura.observacion != null) oCommand.Parameters.AddWithValue("@Fact_Observacion", oFactura.observacion);
                if (oFactura.ComentarioLegal != null) oCommand.Parameters.AddWithValue("@Fact_ComentarioLegal", oFactura.ComentarioLegal);
                if (oFactura.email != null) oCommand.Parameters.AddWithValue("@Fact_Correo", oFactura.email);
                if (oFactura.IdEmisorTipoOperacion != null) oCommand.Parameters.AddWithValue("@ETOp_IdEmisorTipoOperacion", oFactura.IdEmisorTipoOperacion);
                if (oFactura.usuario != null) oCommand.Parameters.AddWithValue("@Fact_Usuario", oFactura.usuario);
                if (oFactura.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fecha = DateTime.ParseExact(oFactura.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@Fact_Fecha", fecha);
                }
                if (oFactura.Ip != null) oCommand.Parameters.AddWithValue("@Fact_Ip", oFactura.Ip);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                TransaccionCorrecta = (FilasAfectadas != -1);
            }
            return TransaccionCorrecta;
        }
    }
}
