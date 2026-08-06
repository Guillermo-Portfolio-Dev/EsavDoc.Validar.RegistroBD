using EsavDoc.Validar.BD.Be.NotaCredito;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.NotaCredito
{
    public class daNotaCreditoDetalle
    {
        public bool Guardar(SqlConnection oConnection, beNotaCreditoDetalle oNotaCreditoDetalle)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoDetalle_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;
                oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoDetalle.accion);
                if (oNotaCreditoDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoDetalle.IdEmisor);
                if (oNotaCreditoDetalle.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoDetalle.serie);
                if (oNotaCreditoDetalle.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoDetalle.numero);
                //if (oNotaCreditoDetalle.IdDetalle != 0) oCommand.Parameters.AddWithValue("@NCDe_IdDetalle", oNotaCreditoDetalle.IdDetalle);
                //if (oNotaCreditoDetalle.IdNotaCredito != 0) oCommand.Parameters.AddWithValue("@NCred_IdNotaCredito", oNotaCreditoDetalle.IdNotaCredito);
                if (oNotaCreditoDetalle.index != 0) oCommand.Parameters.AddWithValue("@NCDe_Index", oNotaCreditoDetalle.index);
                if (oNotaCreditoDetalle.cantidad != 0) oCommand.Parameters.AddWithValue("@NCDe_Cantidad", oNotaCreditoDetalle.cantidad);
                if (oNotaCreditoDetalle.unidadMedida != null) oCommand.Parameters.AddWithValue("@Ca03_Id", oNotaCreditoDetalle.unidadMedida);
                if (oNotaCreditoDetalle.ValorVenta != 0) oCommand.Parameters.AddWithValue("@NCDe_ValorVenta", oNotaCreditoDetalle.ValorVenta);
                if (oNotaCreditoDetalle.Ca02_ValorVenta != null) oCommand.Parameters.AddWithValue("@Ca02_ValorVenta", oNotaCreditoDetalle.Ca02_ValorVenta);
                if (oNotaCreditoDetalle.PrecioVenta != 0) oCommand.Parameters.AddWithValue("@NCDe_PrecioVenta", oNotaCreditoDetalle.PrecioVenta);
                if (oNotaCreditoDetalle.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Ca02_PrecioVenta", oNotaCreditoDetalle.tipoMoneda);
                if (oNotaCreditoDetalle.codigoPrecioUnitario != null) oCommand.Parameters.AddWithValue("@Ca16_PrecioVenta", oNotaCreditoDetalle.codigoPrecioUnitario);
                if (oNotaCreditoDetalle.pctIGV != 0) oCommand.Parameters.AddWithValue("@NCDe_PercentIgv", oNotaCreditoDetalle.pctIGV);
                if (oNotaCreditoDetalle.igv != 0) oCommand.Parameters.AddWithValue("@NCDe_TaxAmountIgv", oNotaCreditoDetalle.igv);
                if (oNotaCreditoDetalle.Ca02_TaxAmountIgv != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmountIgv", oNotaCreditoDetalle.Ca02_TaxAmountIgv);
                if (oNotaCreditoDetalle.igv != 0) oCommand.Parameters.AddWithValue("@NCDe_TaxAmount_TaxSubTotalIgv", oNotaCreditoDetalle.igv);
                if (oNotaCreditoDetalle.Ca02_TaxAmount_TaxSubTotalIgv != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotalIgv", oNotaCreditoDetalle.Ca02_TaxAmount_TaxSubTotalIgv);
                if (oNotaCreditoDetalle.codigoGravExoIna != null) oCommand.Parameters.AddWithValue("@Ca07_TaxAmount_TaxSubTotalIgv", oNotaCreditoDetalle.codigoGravExoIna);
                if (oNotaCreditoDetalle.idIGV != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotalIgv", oNotaCreditoDetalle.idIGV);
                if (oNotaCreditoDetalle.pctISC != 0) oCommand.Parameters.AddWithValue("@NCDe_PercentIsc", oNotaCreditoDetalle.pctISC);
                if (oNotaCreditoDetalle.isc != 0) oCommand.Parameters.AddWithValue("@NCDe_TaxAmountIsc", oNotaCreditoDetalle.isc);
                if (oNotaCreditoDetalle.Ca02_TaxAmountIsc != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmountIsc", oNotaCreditoDetalle.Ca02_TaxAmountIsc);
                if (oNotaCreditoDetalle.TaxAmount_TaxSubTotalIsc != 0) oCommand.Parameters.AddWithValue("@NCDe_TaxAmount_TaxSubTotalIsc", oNotaCreditoDetalle.TaxAmount_TaxSubTotalIsc);
                if (oNotaCreditoDetalle.Ca02_TaxAmount_TaxSubTotalIsc != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotalIsc", oNotaCreditoDetalle.Ca02_TaxAmount_TaxSubTotalIsc);
                if (oNotaCreditoDetalle.codigoTipoISC != null) oCommand.Parameters.AddWithValue("@Ca08_TaxAmount_TaxSubTotalIsc", oNotaCreditoDetalle.codigoTipoISC);
                if (oNotaCreditoDetalle.idISC != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotalIsc", oNotaCreditoDetalle.idISC);
                if (oNotaCreditoDetalle.pctOTH != 0) oCommand.Parameters.AddWithValue("@NCDe_PercentOth", oNotaCreditoDetalle.pctOTH);
                if (oNotaCreditoDetalle.otrosTributosDetalle != 0) oCommand.Parameters.AddWithValue("@NCDe_TaxAmountOth", oNotaCreditoDetalle.otrosTributosDetalle);
                if (oNotaCreditoDetalle.Ca02_TaxAmountOth != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmountOth", oNotaCreditoDetalle.Ca02_TaxAmountOth);
                if (oNotaCreditoDetalle.idOTH != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotalOth", oNotaCreditoDetalle.idOTH);
                if (oNotaCreditoDetalle.descripcion != null) oCommand.Parameters.AddWithValue("@NCDe_Descripcion", oNotaCreditoDetalle.descripcion);
                if (oNotaCreditoDetalle.codigo != null) oCommand.Parameters.AddWithValue("@NCDe_SellerItemIdentification", oNotaCreditoDetalle.codigo);
                if (oNotaCreditoDetalle.codigoSunat != null) oCommand.Parameters.AddWithValue("@NCDe_CommodityClassification", oNotaCreditoDetalle.codigoSunat);
                if (oNotaCreditoDetalle.AdditionalItemPropertyName != null) oCommand.Parameters.AddWithValue("@NCDe_AdditionalItemPropertyName", oNotaCreditoDetalle.AdditionalItemPropertyName);
                if (oNotaCreditoDetalle.Ca55_AdditionalItemProperty != null) oCommand.Parameters.AddWithValue("@Ca55_AdditionalItemProperty", oNotaCreditoDetalle.Ca55_AdditionalItemProperty);
                if (oNotaCreditoDetalle.Ca14_TaxAmount_TaxSubTotalIgv != null) oCommand.Parameters.AddWithValue("@Ca14_TaxAmount_TaxSubTotalIgv", oNotaCreditoDetalle.Ca14_TaxAmount_TaxSubTotalIgv);
                if (oNotaCreditoDetalle.AdditionalItemPropertyValue != null) oCommand.Parameters.AddWithValue("@NCDe_AdditionalItemPropertyValue", oNotaCreditoDetalle.AdditionalItemPropertyValue);
                //if (oNotaCreditoDetalle.UsabilityPeriod != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCDe_UsabilityPeriod", oNotaCreditoDetalle.UsabilityPeriod);
                if (oNotaCreditoDetalle.valorUnitario != 0) oCommand.Parameters.AddWithValue("@NCDe_ValorUnitario", oNotaCreditoDetalle.valorUnitario);
                if (oNotaCreditoDetalle.descuento != 0) oCommand.Parameters.AddWithValue("@NCDe_Descuento", oNotaCreditoDetalle.descuento);
                if (oNotaCreditoDetalle.Ca02_ValorUnitario != null) oCommand.Parameters.AddWithValue("@Ca02_ValorUnitario", oNotaCreditoDetalle.Ca02_ValorUnitario);
                if (oNotaCreditoDetalle.usuario != null) oCommand.Parameters.AddWithValue("@NCDe_Usuario", oNotaCreditoDetalle.usuario);
                //if (oNotaCreditoDetalle.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCDe_Fecha", oNotaCreditoDetalle.Fecha);
                if (oNotaCreditoDetalle.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fecha = DateTime.ParseExact(oNotaCreditoDetalle.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@NCDe_Fecha", fecha);
                }
                oCommand.Parameters.AddWithValue("@NCDe_Ip", "");
                oCommand.Parameters.AddWithValue("@NCDe_Estado", true);
                if (oNotaCreditoDetalle.cantidadICBPER > 0) oCommand.Parameters.AddWithValue("@NCDe_CantidadICBPER", oNotaCreditoDetalle.cantidadICBPER);
                if (oNotaCreditoDetalle.perUnitICBPER > 0) oCommand.Parameters.AddWithValue("@NCDe_PreUnitICBPER", oNotaCreditoDetalle.perUnitICBPER);
                if (oNotaCreditoDetalle.montoICBPER > 0) oCommand.Parameters.AddWithValue("@NCDe_MontoICBPER", oNotaCreditoDetalle.montoICBPER);
                if (oNotaCreditoDetalle.Ca05_TaxAmount_TaxSubTotalICBPER != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotalICBPER", oNotaCreditoDetalle.Ca05_TaxAmount_TaxSubTotalICBPER);
                if (oNotaCreditoDetalle.codigoMotivoDescuento != null) oCommand.Parameters.AddWithValue("@NCDe_CodDescuento", oNotaCreditoDetalle.codigoMotivoDescuento);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
