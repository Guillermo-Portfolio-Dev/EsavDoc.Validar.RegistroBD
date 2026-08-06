using EsavDoc.Validar.BD.Be.GuiaRemision;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.GuiaRemision
{
    public class daGuiaRemisionConductorV2
    {
        public bool Guardar(SqlConnection oConnection, GuiaRemisionConductor oGuiaRemisionConductor)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionConductor_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oGuiaRemisionConductor.rucEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oGuiaRemisionConductor.rucEmisor);
                if (oGuiaRemisionConductor.serie != null) oCommand.Parameters.AddWithValue("@Serie", oGuiaRemisionConductor.serie);
                if (oGuiaRemisionConductor.numero != null) oCommand.Parameters.AddWithValue("@Numero", oGuiaRemisionConductor.numero);
                //oCommand.Parameters.AddWithValue("@GRem_IdGuiaRemision", oGuiaRemisionConductor.IdGuiaRemision);
                //if (oGuiaRemisionConductor.IdConductor != 0) oCommand.Parameters.AddWithValue("@GRCo_IdConductor", oGuiaRemisionConductor.IdConductor);
                if (oGuiaRemisionConductor.itemConductor != 0) oCommand.Parameters.AddWithValue("@GRCo_Index", oGuiaRemisionConductor.itemConductor);
                if (oGuiaRemisionConductor.tipoDocConductor != null) oCommand.Parameters.AddWithValue("@Ca06_IdConductor", oGuiaRemisionConductor.tipoDocConductor);
                if (oGuiaRemisionConductor.tipoConductor != null) oCommand.Parameters.AddWithValue("@GRCo_TipoConductor", oGuiaRemisionConductor.tipoConductor);
                if (oGuiaRemisionConductor.licenciaConductor != null) oCommand.Parameters.AddWithValue("@GRCo_LicenciaConducir", oGuiaRemisionConductor.licenciaConductor);
                if (oGuiaRemisionConductor.nombresConductor != null) oCommand.Parameters.AddWithValue("@GRCo_NombresConductor", oGuiaRemisionConductor.nombresConductor);
                if (oGuiaRemisionConductor.apellidosConductor != null) oCommand.Parameters.AddWithValue("@GRCo_ApellidosConductor", oGuiaRemisionConductor.apellidosConductor);
                if (oGuiaRemisionConductor.nroDocConductor != null) oCommand.Parameters.AddWithValue("@GRCo_NroDocumentoIdentidad", oGuiaRemisionConductor.nroDocConductor);


                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
