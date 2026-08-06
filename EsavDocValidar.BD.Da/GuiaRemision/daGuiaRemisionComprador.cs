using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.GuiaRemision
{
    public class daGuiaRemisionComprador
    {
        public bool Guardar(SqlConnection oConnection, string ruc, string serie, int numero, string razonSocialCom, string nroDocCom, string tipoDocComText, string tipoDocCom)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionComprador_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (ruc != null) oCommand.Parameters.AddWithValue("@IdEmisor", ruc);
                if (serie != null) oCommand.Parameters.AddWithValue("@Serie", serie);
                if (numero != null) oCommand.Parameters.AddWithValue("@Numero", numero);
                //if (tipoDocCom != null) oCommand.Parameters.AddWithValue("@GRCm_Index", tipoDocCom);
                if (nroDocCom != null) oCommand.Parameters.AddWithValue("@GRCm_NroDocumentoIdentidad", nroDocCom);
                if (tipoDocCom != null) oCommand.Parameters.AddWithValue("@Ca06_IdComprador", tipoDocCom);
                if (razonSocialCom != null) oCommand.Parameters.AddWithValue("@GRCm_RazonSocial", razonSocialCom);


                int FilasAfectadas = oCommand.ExecuteNonQuery();

                TransaccionCorrecta = (FilasAfectadas != -1);
            }
            return TransaccionCorrecta;
        }
    }
}
