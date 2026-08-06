using EsavDoc.Validar.BD.Be.GuiaRemision;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.GuiaRemisionTransportista
{
    public class daGuiaTransportistaConductorV2
    {
        public bool Guardar(SqlConnection oConnection, GuiaRemisionConductor oGuiaRemisionConductor)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionTransportistaConductor_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oGuiaRemisionConductor.rucEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oGuiaRemisionConductor.rucEmisor);
                if (oGuiaRemisionConductor.serie != null) oCommand.Parameters.AddWithValue("@Serie", oGuiaRemisionConductor.serie);
                if (oGuiaRemisionConductor.numero != null) oCommand.Parameters.AddWithValue("@Numero", oGuiaRemisionConductor.numero);
                //oCommand.Parameters.AddWithValue("@GRem_IdGuiaRemision", oGuiaRemisionConductor.IdGuiaRemision);
                //if (oGuiaRemisionConductor.IdConductor != 0) oCommand.Parameters.AddWithValue("@GRCo_IdConductor", oGuiaRemisionConductor.IdConductor);
                if (oGuiaRemisionConductor.itemConductor != 0) oCommand.Parameters.AddWithValue("@GTCo_Index", oGuiaRemisionConductor.itemConductor);
                if (oGuiaRemisionConductor.tipoDocConductor != null) oCommand.Parameters.AddWithValue("@Ca06_IdConductor", oGuiaRemisionConductor.tipoDocConductor);
                if (oGuiaRemisionConductor.tipoConductor != null) oCommand.Parameters.AddWithValue("@GTCo_TipoConductor", oGuiaRemisionConductor.tipoConductor);
                if (oGuiaRemisionConductor.licenciaConductor != null) oCommand.Parameters.AddWithValue("@GTCo_LicenciaConducir", oGuiaRemisionConductor.licenciaConductor);
                if (oGuiaRemisionConductor.apellidosConductor != null) oCommand.Parameters.AddWithValue("@GTCo_ApellidosConductor", oGuiaRemisionConductor.apellidosConductor);
                if (oGuiaRemisionConductor.nombresConductor != null) oCommand.Parameters.AddWithValue("@GTCo_NombresConductor", oGuiaRemisionConductor.nombresConductor);
                if (oGuiaRemisionConductor.nroDocConductor != null) oCommand.Parameters.AddWithValue("@GTCo_NroDocumentoIdentidad", oGuiaRemisionConductor.nroDocConductor);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
