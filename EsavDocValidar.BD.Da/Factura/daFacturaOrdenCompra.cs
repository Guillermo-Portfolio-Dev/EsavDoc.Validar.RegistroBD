using EsavDoc.Validar.BD.Be.Factura;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaOrdenCompra
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaOrdenCompra oFacturaOrdenCompra)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaOrdenCompra_Guardar", oConnection, transaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFacturaOrdenCompra.accion);
                if (oFacturaOrdenCompra.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFacturaOrdenCompra.IdEmisor);
                if (oFacturaOrdenCompra.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFacturaOrdenCompra.serie);
                if (oFacturaOrdenCompra.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFacturaOrdenCompra.numero);
                if (oFacturaOrdenCompra.ordenCompra != null) oCommand.Parameters.AddWithValue("@FOCo_ID", oFacturaOrdenCompra.ordenCompra);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
