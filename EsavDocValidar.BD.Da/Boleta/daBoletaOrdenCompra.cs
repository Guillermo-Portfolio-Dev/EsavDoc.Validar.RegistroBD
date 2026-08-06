using EsavDoc.Validar.BD.Be.Boleta;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoletaOrdenCompra
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction sqlTransaction, beBoletaOrdenCompra oBoletaOrdenCompra)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaOrdenCompra_Guardar", oConnection, sqlTransaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oBoletaOrdenCompra.accion);
                if (oBoletaOrdenCompra.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoletaOrdenCompra.IdEmisor);
                if (oBoletaOrdenCompra.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoletaOrdenCompra.serie);
                if (oBoletaOrdenCompra.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoletaOrdenCompra.numero);
                if (oBoletaOrdenCompra.ordenCompra != null) oCommand.Parameters.AddWithValue("@BOCo_ID", oBoletaOrdenCompra.ordenCompra);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
