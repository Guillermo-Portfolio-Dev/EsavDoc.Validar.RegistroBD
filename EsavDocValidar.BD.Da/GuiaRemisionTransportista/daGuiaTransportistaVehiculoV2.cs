using EsavDoc.Validar.BD.Be.GuiaRemision;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.GuiaRemisionTransportista
{
    public class daGuiaTransportistaVehiculoV2
    {
        public bool Guardar(SqlConnection oConnection, GuiaRemisionVehiculo oGuiaRemisionConductor)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionTransportistaVehiculo_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oGuiaRemisionConductor.rucEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oGuiaRemisionConductor.rucEmisor);
                if (oGuiaRemisionConductor.serie != null) oCommand.Parameters.AddWithValue("@Serie", oGuiaRemisionConductor.serie);
                if (oGuiaRemisionConductor.numero != null) oCommand.Parameters.AddWithValue("@Numero", oGuiaRemisionConductor.numero);
                //oCommand.Parameters.AddWithValue("@GRem_IdGuiaRemision", oGuiaRemisionConductor.IdGuiaRemision);
                //if (oGuiaRemisionConductor.IdConductor != 0) oCommand.Parameters.AddWithValue("@GRCo_IdConductor", oGuiaRemisionConductor.IdConductor);
                if (oGuiaRemisionConductor.itemVehiculo != 0) oCommand.Parameters.AddWithValue("@GTVe_Index", oGuiaRemisionConductor.itemVehiculo);
                if (oGuiaRemisionConductor.nroPlaca != null) oCommand.Parameters.AddWithValue("@GTVe_NroPlaca", oGuiaRemisionConductor.nroPlaca);
                if (oGuiaRemisionConductor.marcaAuto != null) oCommand.Parameters.AddWithValue("@GTVe_MarcaAuto", oGuiaRemisionConductor.marcaAuto);
                //if (oGuiaRemisionConductor. != null) oCommand.Parameters.AddWithValue("@GTVe_Principal", oGuiaRemisionConductor.nroDocConductor);
                if (oGuiaRemisionConductor.TUCE != null) oCommand.Parameters.AddWithValue("@GTVe_TarjetaUnicaCirculacion", oGuiaRemisionConductor.TUCE);
                if (oGuiaRemisionConductor.CodigoEntidadAutorizadora != null) oCommand.Parameters.AddWithValue("@GTVe_EntidadEmisoraAutorizacion", oGuiaRemisionConductor.CodigoEntidadAutorizadora);
                if (oGuiaRemisionConductor.NumeroAutorizacion != null) oCommand.Parameters.AddWithValue("@GTVe_NumeroAutorizacion", oGuiaRemisionConductor.NumeroAutorizacion);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
