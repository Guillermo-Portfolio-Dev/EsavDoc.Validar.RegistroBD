using EsavDoc.Validar.BD.Be.GuiaRemisionTransportista;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.GuiaRemisionTransportista
{
    public class daGuiaTransportistaDetalleV2
    {
        public bool Guardar(SqlConnection oConnection, GuiaTrasportistaDetalle oGuiaRemisionDetalle)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionTransportistaDetalle_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oGuiaRemisionDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oGuiaRemisionDetalle.IdEmisor);
                if (oGuiaRemisionDetalle.Serie != null) oCommand.Parameters.AddWithValue("@Serie", oGuiaRemisionDetalle.Serie);
                if (oGuiaRemisionDetalle.Numero != null) oCommand.Parameters.AddWithValue("@Numero", oGuiaRemisionDetalle.Numero);
                //oCommand.Parameters.AddWithValue("@GRem_IdGuiaRemision", oGuiaRemisionDetalle.IdGuiaRemision);
                //if (oGuiaRemisionDetalle.IdDetalle != 0) oCommand.Parameters.AddWithValue("@GRDe_IdDetalle", oGuiaRemisionDetalle.IdDetalle);
                if (oGuiaRemisionDetalle.itemBien != 0) oCommand.Parameters.AddWithValue("@GTDe_NroOrdenItem", oGuiaRemisionDetalle.itemBien);
                if (oGuiaRemisionDetalle.codigoBien != null) oCommand.Parameters.AddWithValue("@GTDe_Codigo", oGuiaRemisionDetalle.codigoBien);
                if (oGuiaRemisionDetalle.codigoSUNAT != null) oCommand.Parameters.AddWithValue("@GTDe_CodigoSunat", oGuiaRemisionDetalle.codigoSUNAT);
                //if (oGuiaRemisionDetalle.GTIN != null) oCommand.Parameters.AddWithValue("@GTDe_GTIN", oGuiaRemisionDetalle.GTIN);
                if (oGuiaRemisionDetalle.descripcionBien != null) oCommand.Parameters.AddWithValue("@GTDe_Descripcion", oGuiaRemisionDetalle.descripcionBien);
                if (oGuiaRemisionDetalle.cantidadBien != 0) oCommand.Parameters.AddWithValue("@GTDe_Cantidad", oGuiaRemisionDetalle.cantidadBien);
                //if (oGuiaRemisionDetalle.PartidaArancelaria != 0) oCommand.Parameters.AddWithValue("@GTDe_PartidaArancelaria", oGuiaRemisionDetalle.PartidaArancelaria);
                //if (oGuiaRemisionDetalle.BienNormalizado != 0) oCommand.Parameters.AddWithValue("@GTDe_BienNormalizado", oGuiaRemisionDetalle.BienNormalizado);
                if (oGuiaRemisionDetalle.unidadMedida != null) oCommand.Parameters.AddWithValue("@Ca03_IdUnidadMedida", oGuiaRemisionDetalle.unidadMedida);
                if (oGuiaRemisionDetalle.precioUnitario != 0) oCommand.Parameters.AddWithValue("@GTDe_PrecioUnitario", oGuiaRemisionDetalle.precioUnitario);
                if (oGuiaRemisionDetalle.valorVenta != 0) oCommand.Parameters.AddWithValue("@GTDe_ValorVenta", oGuiaRemisionDetalle.valorVenta);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
