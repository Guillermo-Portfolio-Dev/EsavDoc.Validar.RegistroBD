using EsavDoc.Validar.BD.Be.GuiaRemision;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.GuiaRemision
{
    public class daGuiaRemisionDetalleV2
    {
        public bool Guardar(SqlConnection oConnection, GuiaRemisionDetalle oGuiaRemisionDetalle)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionDetalle_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oGuiaRemisionDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oGuiaRemisionDetalle.IdEmisor);
                if (oGuiaRemisionDetalle.Serie != null) oCommand.Parameters.AddWithValue("@Serie", oGuiaRemisionDetalle.Serie);
                if (oGuiaRemisionDetalle.Numero != null) oCommand.Parameters.AddWithValue("@Numero", oGuiaRemisionDetalle.Numero);
                //oCommand.Parameters.AddWithValue("@GRem_IdGuiaRemision", oGuiaRemisionDetalle.IdGuiaRemision);
                //if (oGuiaRemisionDetalle.IdDetalle != 0) oCommand.Parameters.AddWithValue("@GRDe_IdDetalle", oGuiaRemisionDetalle.IdDetalle);
                if (oGuiaRemisionDetalle.itemBien != 0) oCommand.Parameters.AddWithValue("@GRDe_NroOrdenItem", oGuiaRemisionDetalle.itemBien);
                if (oGuiaRemisionDetalle.codigoBien != null) oCommand.Parameters.AddWithValue("@GRDe_Codigo", oGuiaRemisionDetalle.codigoBien);
                if (oGuiaRemisionDetalle.codigoSUNAT != null) oCommand.Parameters.AddWithValue("@GRDe_CodigoSunat", oGuiaRemisionDetalle.codigoSUNAT);
                if (oGuiaRemisionDetalle.descripcionBien != null) oCommand.Parameters.AddWithValue("@GRDe_Descripcion", oGuiaRemisionDetalle.descripcionBien);
                if (oGuiaRemisionDetalle.cantidadBien != 0) oCommand.Parameters.AddWithValue("@GRDe_Cantidad", oGuiaRemisionDetalle.cantidadBien);
                if (oGuiaRemisionDetalle.unidadMedida != null) oCommand.Parameters.AddWithValue("@Ca03_IdUnidadMedida", oGuiaRemisionDetalle.unidadMedida);
                if (oGuiaRemisionDetalle.precioUnitario != 0) oCommand.Parameters.AddWithValue("@GRDe_PrecioUnitario", oGuiaRemisionDetalle.precioUnitario);
                if (oGuiaRemisionDetalle.valorVenta != 0) oCommand.Parameters.AddWithValue("@GRDe_ValorVenta", oGuiaRemisionDetalle.valorVenta);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
