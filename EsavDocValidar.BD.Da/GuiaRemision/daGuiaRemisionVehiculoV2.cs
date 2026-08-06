using EsavDoc.Validar.BD.Be.GuiaRemision;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.GuiaRemision
{
    public class daGuiaRemisionVehiculoV2
    {
        public bool Guardar(SqlConnection oConnection, GuiaRemisionVehiculo oGuiaRemisionVehiculo)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionVehiculo_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oGuiaRemisionVehiculo.rucEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oGuiaRemisionVehiculo.rucEmisor);
                if (oGuiaRemisionVehiculo.serie != null) oCommand.Parameters.AddWithValue("@Serie", oGuiaRemisionVehiculo.serie);
                if (oGuiaRemisionVehiculo.numero != null) oCommand.Parameters.AddWithValue("@Numero", oGuiaRemisionVehiculo.numero);
                //oCommand.Parameters.AddWithValue("@GRem_IdGuiaRemision", oGuiaRemisionVehiculo.IdGuiaRemision);
                //if (oGuiaRemisionVehiculo.IdVehiculo != 0) oCommand.Parameters.AddWithValue("@GRVe_IdVehiculo", oGuiaRemisionVehiculo.IdVehiculo);
                if (oGuiaRemisionVehiculo.itemVehiculo != 0) oCommand.Parameters.AddWithValue("@GRVe_Index", oGuiaRemisionVehiculo.itemVehiculo);
                if (oGuiaRemisionVehiculo.nroPlaca != null) oCommand.Parameters.AddWithValue("@GRVe_NroPlaca", oGuiaRemisionVehiculo.nroPlaca);
                if (oGuiaRemisionVehiculo.marcaAuto != null) oCommand.Parameters.AddWithValue("@GRVe_MarcaAuto", oGuiaRemisionVehiculo.marcaAuto);
                oCommand.Parameters.AddWithValue("@GRVe_Principal", oGuiaRemisionVehiculo.Principal);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
