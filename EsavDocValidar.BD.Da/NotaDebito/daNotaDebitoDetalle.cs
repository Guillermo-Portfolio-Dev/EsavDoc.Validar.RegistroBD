using EsavDoc.Validar.BD.Be.NotaDebito;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.NotaDebito
{
    public class daNotaDebitoDetalle
    {
        public bool Guardar(SqlConnection oConnection, beNotaDebitoDetalle oNotaDebitoDetalle)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoDetalle_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;
                oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoDetalle.accion);
                if (oNotaDebitoDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoDetalle.IdEmisor);
                if (oNotaDebitoDetalle.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoDetalle.serie);
                if (oNotaDebitoDetalle.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoDetalle.numero);
                if (oNotaDebitoDetalle.index != 0) oCommand.Parameters.AddWithValue("@NDDe_Index", oNotaDebitoDetalle.index);
                if (oNotaDebitoDetalle.cantidad != 0) oCommand.Parameters.AddWithValue("@NDDe_Cantidad", oNotaDebitoDetalle.cantidad);
                if (oNotaDebitoDetalle.unidadMedida != null) oCommand.Parameters.AddWithValue("@Ca03_Id", oNotaDebitoDetalle.unidadMedida);
                if (oNotaDebitoDetalle.ValorVenta != 0) oCommand.Parameters.AddWithValue("@NDDe_ValorVenta", oNotaDebitoDetalle.ValorVenta);
                if (oNotaDebitoDetalle.Ca02_ValorVenta != null) oCommand.Parameters.AddWithValue("@Ca02_ValorVenta", oNotaDebitoDetalle.Ca02_ValorVenta);
                if (oNotaDebitoDetalle.PrecioVenta != 0) oCommand.Parameters.AddWithValue("@NDDe_PrecioVenta", oNotaDebitoDetalle.PrecioVenta);
                if (oNotaDebitoDetalle.Ca02_PrecioVenta != null) oCommand.Parameters.AddWithValue("@Ca02_PrecioVenta", oNotaDebitoDetalle.Ca02_PrecioVenta);
                if (oNotaDebitoDetalle.codigoPrecioUnitario != null) oCommand.Parameters.AddWithValue("@Ca16_PrecioVenta", oNotaDebitoDetalle.codigoPrecioUnitario);
                if (oNotaDebitoDetalle.pctIGV != 0) oCommand.Parameters.AddWithValue("@NDDe_PercentIgv", oNotaDebitoDetalle.pctIGV);
                if (oNotaDebitoDetalle.igv != 0) oCommand.Parameters.AddWithValue("@NDDe_TaxAmountIgv", oNotaDebitoDetalle.igv);
                if (oNotaDebitoDetalle.Ca02_TaxAmountIgv != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmountIgv", oNotaDebitoDetalle.Ca02_TaxAmountIgv);
                if (oNotaDebitoDetalle.igv != 0) oCommand.Parameters.AddWithValue("@NDDe_TaxAmount_TaxSubTotalIgv", oNotaDebitoDetalle.igv);
                if (oNotaDebitoDetalle.Ca02_TaxAmount_TaxSubTotalIgv != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotalIgv", oNotaDebitoDetalle.Ca02_TaxAmount_TaxSubTotalIgv);
                if (oNotaDebitoDetalle.codigoGravExoIna != null) oCommand.Parameters.AddWithValue("@Ca07_TaxAmount_TaxSubTotalIgv", oNotaDebitoDetalle.codigoGravExoIna);
                if (oNotaDebitoDetalle.idIGV != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotalIgv", oNotaDebitoDetalle.idIGV);
                if (oNotaDebitoDetalle.PorcentajeIsc != 0) oCommand.Parameters.AddWithValue("@NDDe_PercentIsc", oNotaDebitoDetalle.PorcentajeIsc);
                if (oNotaDebitoDetalle.isc != 0) oCommand.Parameters.AddWithValue("@NDDe_TaxAmountIsc", oNotaDebitoDetalle.isc);
                if (oNotaDebitoDetalle.Ca02_TaxAmountIsc != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmountIsc", oNotaDebitoDetalle.Ca02_TaxAmountIsc);
                if (oNotaDebitoDetalle.isc != 0) oCommand.Parameters.AddWithValue("@NDDe_TaxAmount_TaxSubTotalIsc", oNotaDebitoDetalle.isc);
                if (oNotaDebitoDetalle.Ca02_TaxAmount_TaxSubTotalIsc != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotalIsc", oNotaDebitoDetalle.Ca02_TaxAmount_TaxSubTotalIsc);
                if (oNotaDebitoDetalle.tipoISC != null) oCommand.Parameters.AddWithValue("@Ca08_TaxAmount_TaxSubTotalIsc", oNotaDebitoDetalle.tipoISC);
                if (oNotaDebitoDetalle.idISC != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotalIsc", oNotaDebitoDetalle.idISC);
                if (oNotaDebitoDetalle.pctOTH != 0) oCommand.Parameters.AddWithValue("@NDDe_PercentOth", oNotaDebitoDetalle.pctOTH);
                if (oNotaDebitoDetalle.otrosTributosDetalle != 0) oCommand.Parameters.AddWithValue("@NDDe_TaxAmountOth", oNotaDebitoDetalle.otrosTributosDetalle);
                if (oNotaDebitoDetalle.Ca02_TaxAmountOth != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmountOth", oNotaDebitoDetalle.Ca02_TaxAmountOth);
                if (oNotaDebitoDetalle.idOTH != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotalOth", oNotaDebitoDetalle.idOTH);
                if (oNotaDebitoDetalle.descripcion != null) oCommand.Parameters.AddWithValue("@NDDe_Descripcion", oNotaDebitoDetalle.descripcion);
                if (oNotaDebitoDetalle.codigo != null) oCommand.Parameters.AddWithValue("@NDDe_SellerItemIdentification", oNotaDebitoDetalle.codigo);
                if (oNotaDebitoDetalle.codigoSunat != null) oCommand.Parameters.AddWithValue("@NDDe_CommodityClassification", oNotaDebitoDetalle.codigoSunat);
                if (oNotaDebitoDetalle.AdditionalItemPropertyName != null) oCommand.Parameters.AddWithValue("@NDDe_AdditionalItemPropertyName", oNotaDebitoDetalle.AdditionalItemPropertyName);
                if (oNotaDebitoDetalle.Ca55_AdditionalItemProperty != null) oCommand.Parameters.AddWithValue("@Ca55_AdditionalItemProperty", oNotaDebitoDetalle.Ca55_AdditionalItemProperty);
                if (oNotaDebitoDetalle.AdditionalItemPropertyValue != null) oCommand.Parameters.AddWithValue("@NDDe_AdditionalItemPropertyValue", oNotaDebitoDetalle.AdditionalItemPropertyValue);
                if (oNotaDebitoDetalle.UsabilityPeriod != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NDDe_UsabilityPeriod", oNotaDebitoDetalle.UsabilityPeriod);
                if (oNotaDebitoDetalle.valorUnitario != 0) oCommand.Parameters.AddWithValue("@NDDe_ValorUnitario", oNotaDebitoDetalle.valorUnitario);
                if (oNotaDebitoDetalle.Ca02_ValorUnitario != null) oCommand.Parameters.AddWithValue("@Ca02_ValorUnitario", oNotaDebitoDetalle.Ca02_ValorUnitario);
                if (oNotaDebitoDetalle.usuario != null) oCommand.Parameters.AddWithValue("@NDDe_Usuario", oNotaDebitoDetalle.usuario);
                if (oNotaDebitoDetalle.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fecha = DateTime.ParseExact(oNotaDebitoDetalle.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@NDDe_Fecha", fecha);
                }
                oCommand.Parameters.AddWithValue("@NDDe_Ip", "");
                oCommand.Parameters.AddWithValue("@NDDe_Estado", true);
                if (oNotaDebitoDetalle.cantidadICBPER > 0) oCommand.Parameters.AddWithValue("@NDDe_CantidadICBPER", oNotaDebitoDetalle.cantidadICBPER);
                if (oNotaDebitoDetalle.perUnitICBPER > 0) oCommand.Parameters.AddWithValue("@NDDe_PreUnitICBPER", oNotaDebitoDetalle.perUnitICBPER);
                if (oNotaDebitoDetalle.montoICBPER > 0) oCommand.Parameters.AddWithValue("@NDDe_MontoICBPER", oNotaDebitoDetalle.montoICBPER);
                if (oNotaDebitoDetalle.idICBPER != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotalICBPER", oNotaDebitoDetalle.idICBPER);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
