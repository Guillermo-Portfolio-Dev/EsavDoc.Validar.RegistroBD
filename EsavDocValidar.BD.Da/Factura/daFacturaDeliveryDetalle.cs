using EsavDoc.Validar.BD.Be.Factura;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaDeliveryDetalle
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaDeliveryDetalle oFacturaDeliveryDetalle)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaDeliveryDetalle_Guardar", oConnection, transaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFacturaDeliveryDetalle.Accion);
                if (oFacturaDeliveryDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@Fact_IdEmisor", oFacturaDeliveryDetalle.IdEmisor);
                if (oFacturaDeliveryDetalle.Serie != null) oCommand.Parameters.AddWithValue("@Fact_Serie", oFacturaDeliveryDetalle.Serie);
                if (oFacturaDeliveryDetalle.Numero != null) oCommand.Parameters.AddWithValue("@Fact_Numero", oFacturaDeliveryDetalle.Numero);
                if (oFacturaDeliveryDetalle.IdDetalle != null) oCommand.Parameters.AddWithValue("@FDDe_IdDetalle", oFacturaDeliveryDetalle.IdDetalle);

                if (oFacturaDeliveryDetalle.idPropiedad != null) oCommand.Parameters.AddWithValue("@FDDe_CampoCodigo", oFacturaDeliveryDetalle.idPropiedad);
                if (oFacturaDeliveryDetalle.descripcionPropiedad != null) oCommand.Parameters.AddWithValue("@FDDe_CampoNombre", oFacturaDeliveryDetalle.descripcionPropiedad);
                if (oFacturaDeliveryDetalle.valorPropiedad != null) oCommand.Parameters.AddWithValue("@FDDe_CampoValor", oFacturaDeliveryDetalle.valorPropiedad);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas == -1) TransaccionCorrecta = false;

            }
            return TransaccionCorrecta;
        }
    }
}
