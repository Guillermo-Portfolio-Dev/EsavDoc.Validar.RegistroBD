using EsavDoc.Validar.BD.Be.ValeCredito;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.ValeCredito
{
    public class daValeCreditoDetalle
    {
        public bool Guardar(SqlConnection oConnection, beValeCreditoDetalle oValeCreditoDetalle)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_ValeCreditoDetalle_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oValeCreditoDetalle.accion);
                if (oValeCreditoDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oValeCreditoDetalle.IdEmisor);
                if (oValeCreditoDetalle.serie != null) oCommand.Parameters.AddWithValue("@Seri_IdSerie", oValeCreditoDetalle.serie);
                if (oValeCreditoDetalle.numero != null) oCommand.Parameters.AddWithValue("@VCre_Numero", oValeCreditoDetalle.numero);
                if (oValeCreditoDetalle.index != null) oCommand.Parameters.AddWithValue("@VCDe_NroItem", oValeCreditoDetalle.index);
                if (oValeCreditoDetalle.codigo != null) oCommand.Parameters.AddWithValue("@VCDe_Codigo", oValeCreditoDetalle.codigo);
                if (oValeCreditoDetalle.unidadMedida != null) oCommand.Parameters.AddWithValue("@Ca03_Id", oValeCreditoDetalle.unidadMedida);
                if (oValeCreditoDetalle.descripcion != null) oCommand.Parameters.AddWithValue("@VCDe_Descripcion", oValeCreditoDetalle.descripcion);
                if (oValeCreditoDetalle.cantidad != 0) oCommand.Parameters.AddWithValue("@VCDe_Cantidad", oValeCreditoDetalle.cantidad);
                if (oValeCreditoDetalle.valorUnitario != 0) oCommand.Parameters.AddWithValue("@VCDe_ValorUnitario", oValeCreditoDetalle.valorUnitario);
                if (oValeCreditoDetalle.precioUnitario != 0) oCommand.Parameters.AddWithValue("@VCDe_PrecioUnitario", oValeCreditoDetalle.precioUnitario);
                if (oValeCreditoDetalle.igv != 0) oCommand.Parameters.AddWithValue("@VCDe_Igv", oValeCreditoDetalle.igv);
                if (oValeCreditoDetalle.graExoIna != null) oCommand.Parameters.AddWithValue("@VCDe_TipoIgv", oValeCreditoDetalle.graExoIna);
                if (oValeCreditoDetalle.isc != 0) oCommand.Parameters.AddWithValue("@VCDe_Isc", oValeCreditoDetalle.isc);
                if (oValeCreditoDetalle.codigoTipoISC != null) oCommand.Parameters.AddWithValue("@VCDe_TipoIsc", oValeCreditoDetalle.codigoTipoISC);
                if (oValeCreditoDetalle.otrosTributosDetalle != 0) oCommand.Parameters.AddWithValue("@VCDe_Oth", oValeCreditoDetalle.otrosTributosDetalle);
                if (oValeCreditoDetalle.TipoOth != null) oCommand.Parameters.AddWithValue("@VCDe_TipoOth", oValeCreditoDetalle.TipoOth);
                if (oValeCreditoDetalle.otrosCargosDetalle != 0) oCommand.Parameters.AddWithValue("@VCDe_OtroCargo", oValeCreditoDetalle.otrosCargosDetalle);
                if (oValeCreditoDetalle.Descuento != 0) oCommand.Parameters.AddWithValue("@VCDe_Descuento", oValeCreditoDetalle.Descuento);
                if (oValeCreditoDetalle.baseImponible != 0) oCommand.Parameters.AddWithValue("@VCDe_BaseImponible", oValeCreditoDetalle.baseImponible);
                if (oValeCreditoDetalle.baseImponible != 0) oCommand.Parameters.AddWithValue("@VCDe_ValorVenta", oValeCreditoDetalle.baseImponible);
                if (oValeCreditoDetalle.importeTotalItem != 0) oCommand.Parameters.AddWithValue("@VCDe_PrecioVenta", oValeCreditoDetalle.importeTotalItem);
                if (oValeCreditoDetalle.codigoGravExoIna != null) oCommand.Parameters.AddWithValue("@VCDe_CodigoGravExoIna", oValeCreditoDetalle.codigoGravExoIna);
                if (oValeCreditoDetalle.graExoIna != null) oCommand.Parameters.AddWithValue("@VCDe_GravExoIna", oValeCreditoDetalle.graExoIna);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas == -1)
                {
                    TransaccionCorrecta = false;
                }
            }
            return TransaccionCorrecta;
        }
    }
}
