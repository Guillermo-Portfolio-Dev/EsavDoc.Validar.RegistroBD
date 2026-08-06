using EsavDoc.Validar.BD.Be.Boleta;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoleta
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction sqlTransaction, beBoleta oBoleta)
        {
            bool TransaccionCorrecta = true;
            //OutIdBoleta = 0;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_Boleta_Guardar", oConnection, sqlTransaction))
            {
                oCommand.CommandTimeout = 180;
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oBoleta.accion);
                oCommand.Parameters.AddWithValue("@Bole_UBLVersionID", oBoleta.vUbl);
                oCommand.Parameters.AddWithValue("@Bole_CustomizationID", oBoleta.vCustomID);
                if (oBoleta.idTipoBoleta != null) oCommand.Parameters.AddWithValue("@Bole_ProfileID", oBoleta.idTipoBoleta);
                if (oBoleta.IdSucursal != null) oCommand.Parameters.AddWithValue("@Sucu_IdSucursal", oBoleta.IdSucursal);
                oCommand.Parameters.AddWithValue("@Bole_ID@Serie", oBoleta.serie);
                if (oBoleta.numero != 0) oCommand.Parameters.AddWithValue("@Bole_ID@Numero", oBoleta.numero);
                if (oBoleta.fechaEmision != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaEmision = DateTime.ParseExact(oBoleta.fechaEmision + ' ' + oBoleta.horaEmision, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@Bole_IssueDate", fechaEmision);
                }
                if (!string.IsNullOrEmpty(oBoleta.fechaVencimiento) && oBoleta.fechaVencimiento != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaVencimiento = DateTime.ParseExact(oBoleta.fechaVencimiento, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@Bole_DueDate", fechaVencimiento);
                }
                if (oBoleta.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Bole_InvoiceTypeCode", oBoleta.tipoDocEmision);
                if (oBoleta.Note != null) oCommand.Parameters.AddWithValue("@Bole_Note", oBoleta.Note);
                if (oBoleta.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Bole_DocumentCurrencyCode", oBoleta.tipoMoneda);
                if (oBoleta.LineCountNumeric != 0) oCommand.Parameters.AddWithValue("@Bole_LineCountNumeric", oBoleta.LineCountNumeric);
                if (oBoleta.OrderReference_ID != null) oCommand.Parameters.AddWithValue("@Bole_OrderReference_ID", oBoleta.OrderReference_ID);
                if (oBoleta.razonsocialEmisor != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PartyName_Name", oBoleta.razonsocialEmisor);
                if (oBoleta.razonsocialEmisor != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PartyTaxScheme_RegistrationName", oBoleta.razonsocialEmisor);
                if (oBoleta.rucEmisor != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PartyTaxScheme_CompanyID", oBoleta.rucEmisor);
                if (oBoleta.tipoDocEmisor != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PartyTaxScheme_CompanyID@SchemeID", oBoleta.tipoDocEmisor);
                if (oBoleta.sucursalEmisor.codLocalSunat != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PartyTaxScheme_RegistrationAddess_AddressTypeCode", oBoleta.sucursalEmisor.codLocalSunat);
                if (oBoleta.sucursalEmisor.ubigeo != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PostalAddress_ID", oBoleta.sucursalEmisor.ubigeo);
                if (oBoleta.sucursalEmisor.direccionSucursal != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PostalAddress_StreetName", oBoleta.sucursalEmisor.direccionSucursal);
                if (oBoleta.AccountingSupplierParty_Party_PostalAddress_CitySubdivisionName != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PostalAddress_CitySubdivisionName", oBoleta.AccountingSupplierParty_Party_PostalAddress_CitySubdivisionName);
                if (oBoleta.sucursalEmisor.departamento != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PostalAddress_CityName", oBoleta.sucursalEmisor.departamento);
                if (oBoleta.sucursalEmisor.provincia != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PostalAddress_CountrySubentity", oBoleta.sucursalEmisor.provincia);
                if (oBoleta.sucursalEmisor.distrito != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PostalAddress_District", oBoleta.sucursalEmisor.distrito);
                if (oBoleta.AccountingSupplierParty_Party_PostalAddress_Country_IdentificationCode != null) oCommand.Parameters.AddWithValue("@Bole_AccountingSupplierParty_Party_PostalAddress_Country_IdentificationCode", oBoleta.AccountingSupplierParty_Party_PostalAddress_Country_IdentificationCode);
                if (oBoleta.razonSocial != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PartyName_Name", oBoleta.razonSocial);
                if (oBoleta.razonSocial != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PartyTaxScheme_RegistrationName", oBoleta.razonSocial);
                if (oBoleta.docIdentidad != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PartyTaxScheme_CompanyID", oBoleta.docIdentidad);
                if (oBoleta.tipoDocumento != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PartyTaxScheme_CompanyID@SchemeID", oBoleta.tipoDocumento);
                if (oBoleta.AccountingCustomerParty_Party_PartyTaxScheme_RegistrationAddess_AddressTypeCode != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PartyTaxScheme_RegistrationAddess_AddressTypeCode", oBoleta.AccountingCustomerParty_Party_PartyTaxScheme_RegistrationAddess_AddressTypeCode);
                if (oBoleta.ubigeo != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PostalAddress_ID", oBoleta.ubigeo);
                if (oBoleta.direccion != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PostalAddress_StreetName", oBoleta.direccion);
                if (oBoleta.AccountingCustomerParty_Party_PostalAddress_CitySubdivisionName != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PostalAddress_CitySubdivisionName", oBoleta.AccountingCustomerParty_Party_PostalAddress_CitySubdivisionName);
                if (oBoleta.departamento != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PostalAddress_CityName", oBoleta.departamento);
                if (oBoleta.provincia != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PostalAddress_CountrySubentity", oBoleta.provincia);
                if (oBoleta.distrito != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PostalAddress_District", oBoleta.distrito);
                if (oBoleta.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Bole_AccountingCustomerParty_Party_PostalAddress_Country_IdentificationCode", oBoleta.tipoMoneda);
                //oCommand.Parameters.AddWithValue("@Bole_TieneAsociado", oBoleta.tieneAsociado);
                //if (oBoleta.tipoDocumentoAsociado != null) oCommand.Parameters.AddWithValue("@Ca06_IdAsociado", oBoleta.tipoDocumentoAsociado);
                //if (oBoleta.docIdentidadAsociado != null) oCommand.Parameters.AddWithValue("@Bole_NroDocumentoIdentidadAsociado", oBoleta.docIdentidadAsociado);
                //if (oBoleta.razonSocialAsociado != null) oCommand.Parameters.AddWithValue("@Bole_RazonSocialAsociado", oBoleta.razonSocialAsociado);
                if (oBoleta.cuentaDetraccion != null) oCommand.Parameters.AddWithValue("@Bole_PaymentMeans_PayeeFinancialAccount_ID", oBoleta.cuentaDetraccion);
                if (oBoleta.PaymentTerms_ID != null) oCommand.Parameters.AddWithValue("@Bole_PaymentTerms_ID", oBoleta.PaymentTerms_ID);
                if (oBoleta.PaymentTerms_PaymentPercent != 0) oCommand.Parameters.AddWithValue("@Bole_PaymentTerms_PaymentPercent", oBoleta.PaymentTerms_PaymentPercent);
                if (oBoleta.PaymentTerms_Amount != 0) oCommand.Parameters.AddWithValue("@Bole_PaymentTerms_Amount", oBoleta.PaymentTerms_Amount);
                if (oBoleta.PrepaidPayment_ID != null) oCommand.Parameters.AddWithValue("@Bole_PrepaidPayment_ID", oBoleta.PrepaidPayment_ID);
                if (oBoleta.PrepaidPayment_ID_SchemeID != null) oCommand.Parameters.AddWithValue("@Bole_PrepaidPayment_ID@SchemeID", oBoleta.PrepaidPayment_ID_SchemeID);
                if (oBoleta.PrepaidPayment_PaidAmount != 0) oCommand.Parameters.AddWithValue("@Bole_PrepaidPayment_PaidAmount", oBoleta.PrepaidPayment_PaidAmount);
                if (oBoleta.PrepaidPayment_PaidAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Bole_PrepaidPayment_PaidAmount@CurrencyID", oBoleta.PrepaidPayment_PaidAmount_CurrencyID);
                if (oBoleta.PrepaidPayment_InstructionID != null) oCommand.Parameters.AddWithValue("@Bole_PrepaidPayment_InstructionID", oBoleta.PrepaidPayment_InstructionID);
                if (oBoleta.PrepaidPayment_InstructionID_SchemeID != null) oCommand.Parameters.AddWithValue("@Bole_PrepaidPayment_InstructionID@SchemeID", oBoleta.PrepaidPayment_InstructionID_SchemeID);
                oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_ChargeIndicator", oBoleta.AllowanceCharge_ChargeIndicator);
                if (oBoleta.AllowanceCharge_AllowanceChargeReasonCode != null) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_AllowanceChargeReasonCode", oBoleta.AllowanceCharge_AllowanceChargeReasonCode);
                if (oBoleta.AllowanceCharge_MultiplierFactorNumeric != 0) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_MultiplierFactorNumeric", oBoleta.AllowanceCharge_MultiplierFactorNumeric);
                if (oBoleta.AllowanceCharge_Amount != 0) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_Amount", oBoleta.AllowanceCharge_Amount);
                if (oBoleta.AllowanceCharge_Amount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_Amount@CurrencyID", oBoleta.AllowanceCharge_Amount_CurrencyID);
                if (oBoleta.AllowanceCharge_BaseAmount != 0) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_BaseAmount", oBoleta.AllowanceCharge_BaseAmount);
                if (oBoleta.AllowanceCharge_BaseAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Bole_AllowanceCharge_BaseAmount@CurrencyID", oBoleta.AllowanceCharge_BaseAmount_CurrencyID);
                if (oBoleta.LegalMonetaryTotal_LineExtensionAmount != 0) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_LineExtensionAmount", oBoleta.LegalMonetaryTotal_LineExtensionAmount);
                if (oBoleta.LegalMonetaryTotal_LineExtensionAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_LineExtensionAmount@CurrencyID", oBoleta.LegalMonetaryTotal_LineExtensionAmount_CurrencyID);
                if (oBoleta.LegalMonetaryTotal_TaxInclusiveAmount != 0) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_TaxInclusiveAmount", oBoleta.LegalMonetaryTotal_TaxInclusiveAmount);
                if (oBoleta.LegalMonetaryTotal_TaxInclusiveAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_TaxInclusiveAmount@CurrencyID", oBoleta.LegalMonetaryTotal_TaxInclusiveAmount_CurrencyID);
                if (oBoleta.LegalMonetaryTotal_AllowanceTotalAmount != 0) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_AllowanceTotalAmount", oBoleta.LegalMonetaryTotal_AllowanceTotalAmount);
                if (oBoleta.LegalMonetaryTotal_AllowanceTotalAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_AllowanceTotalAmount@CurrencyID", oBoleta.LegalMonetaryTotal_AllowanceTotalAmount_CurrencyID);
                if (oBoleta.LegalMonetaryTotal_ChargeTotalAmount != 0) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_ChargeTotalAmount", oBoleta.LegalMonetaryTotal_ChargeTotalAmount);
                if (oBoleta.LegalMonetaryTotal_ChargeTotalAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_ChargeTotalAmount@CurrencyID", oBoleta.LegalMonetaryTotal_ChargeTotalAmount_CurrencyID);
                if (oBoleta.LegalMonetaryTotal_PrepaidAmount != 0) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_PrepaidAmount", oBoleta.LegalMonetaryTotal_PrepaidAmount);
                if (oBoleta.LegalMonetaryTotal_PrepaidAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_PrepaidAmount@CurrencyID", oBoleta.LegalMonetaryTotal_PrepaidAmount_CurrencyID);
                if (oBoleta.LegalMonetaryTotal_PayableAmount != 0) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_PayableAmount", oBoleta.LegalMonetaryTotal_PayableAmount);
                if (oBoleta.LegalMonetaryTotal_PayableAmount_CurrencyID != null) oCommand.Parameters.AddWithValue("@Bole_LegalMonetaryTotal_PayableAmount@CurrencyID", oBoleta.LegalMonetaryTotal_PayableAmount_CurrencyID);
                if (oBoleta.anticipo) oCommand.Parameters.AddWithValue("@Bole_Anticipo", oBoleta.anticipo);
                if (oBoleta.BaseImponible != 0) oCommand.Parameters.AddWithValue("@Bole_BaseImponible", oBoleta.BaseImponible);
                if (oBoleta.ImporteTotalReferencia != 0) oCommand.Parameters.AddWithValue("@Bole_ImporteTotalReferencia", oBoleta.ImporteTotalReferencia);
                if (oBoleta.observacion != null) oCommand.Parameters.AddWithValue("@Bole_Observacion", oBoleta.observacion);
                if (oBoleta.ComentarioLegal != null) oCommand.Parameters.AddWithValue("@Bole_ComentarioLegal", oBoleta.ComentarioLegal);
                if (oBoleta.email != null) oCommand.Parameters.AddWithValue("@Bole_Correo", oBoleta.email);
                if (oBoleta.IdEmisorTipoOperacion != null) oCommand.Parameters.AddWithValue("@ETOp_IdEmisorTipoOperacion", oBoleta.IdEmisorTipoOperacion);
                if (oBoleta.usuario != null) oCommand.Parameters.AddWithValue("@Bole_Usuario", oBoleta.usuario);
                if (oBoleta.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fecha = DateTime.ParseExact(oBoleta.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@Bole_Fecha", fecha);
                }
                if (oBoleta.Ip != null) oCommand.Parameters.AddWithValue("@Bole_Ip", oBoleta.Ip);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                TransaccionCorrecta = (FilasAfectadas != -1);
            }
            return TransaccionCorrecta;
        }
    }
}
