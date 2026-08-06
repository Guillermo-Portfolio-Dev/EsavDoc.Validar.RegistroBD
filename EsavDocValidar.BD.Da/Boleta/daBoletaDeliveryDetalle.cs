using EsavDoc.Validar.BD.Be.Boleta;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoletaDeliveryDetalle
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction sqlTransaction, beBoletaDeliveryDetalle oBoletaDeliveryDetalle)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaDeliveryDetalle_Guardar", oConnection, sqlTransaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oBoletaDeliveryDetalle.Accion);
                if (oBoletaDeliveryDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@Bole_IdEmisor", oBoletaDeliveryDetalle.IdEmisor);
                if (oBoletaDeliveryDetalle.Serie != null) oCommand.Parameters.AddWithValue("@Bole_Serie", oBoletaDeliveryDetalle.Serie);
                if (oBoletaDeliveryDetalle.Numero != null) oCommand.Parameters.AddWithValue("@Bole_Numero", oBoletaDeliveryDetalle.Numero);
                if (oBoletaDeliveryDetalle.IdDetalle != null) oCommand.Parameters.AddWithValue("@BDDe_IdDetalle", oBoletaDeliveryDetalle.IdDetalle);

                if (oBoletaDeliveryDetalle.idPropiedad != null) oCommand.Parameters.AddWithValue("@BDDe_CampoCodigo", oBoletaDeliveryDetalle.idPropiedad);
                if (oBoletaDeliveryDetalle.descripcionPropiedad != null) oCommand.Parameters.AddWithValue("@BDDe_CampoNombre", oBoletaDeliveryDetalle.descripcionPropiedad);
                if (oBoletaDeliveryDetalle.valorPropiedad != null) oCommand.Parameters.AddWithValue("@BDDe_CampoValor", oBoletaDeliveryDetalle.valorPropiedad);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas == -1) TransaccionCorrecta = false;

            }
            return TransaccionCorrecta;
        }
    }
}
