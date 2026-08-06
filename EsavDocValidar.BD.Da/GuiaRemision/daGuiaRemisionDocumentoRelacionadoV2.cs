using EsavDoc.Validar.BD.Be.GuiaRemision;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.GuiaRemision
{
    public class daGuiaRemisionDocumentoRelacionadoV2
    {
        public bool Guardar(SqlConnection oConnection, GuiaRemisionDocumentoRelacionado oGuiaRemisionDocumentoRelacionado)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionDocumentoRelacionado_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oGuiaRemisionDocumentoRelacionado.rucEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oGuiaRemisionDocumentoRelacionado.rucEmisor);
                if (oGuiaRemisionDocumentoRelacionado.serie != null) oCommand.Parameters.AddWithValue("@Serie", oGuiaRemisionDocumentoRelacionado.serie);
                if (oGuiaRemisionDocumentoRelacionado.numero != null) oCommand.Parameters.AddWithValue("@Numero", oGuiaRemisionDocumentoRelacionado.numero);
                //oCommand.Parameters.AddWithValue("@GRem_IdGuiaRemision", oGuiaRemisionDocumentoRelacionado.IdGuiaRemision);
                //if (oGuiaRemisionDocumentoRelacionado.IdDocumentoRelacionado != 0) oCommand.Parameters.AddWithValue("@GRDR_IdDocumentoRelacionado", oGuiaRemisionDocumentoRelacionado.IdDocumentoRelacionado);
                if (oGuiaRemisionDocumentoRelacionado.itemDocRel != 0) oCommand.Parameters.AddWithValue("@GRDR_Index", oGuiaRemisionDocumentoRelacionado.itemDocRel);
                if (oGuiaRemisionDocumentoRelacionado.codigoDocRel != null) oCommand.Parameters.AddWithValue("@Ca21_IdDocumentoRelacionado", oGuiaRemisionDocumentoRelacionado.codigoDocRel);
                if (oGuiaRemisionDocumentoRelacionado.nroDocRel != null) oCommand.Parameters.AddWithValue("@GRDR_NroDocumentoRelacionado", oGuiaRemisionDocumentoRelacionado.nroDocRel);
                if (oGuiaRemisionDocumentoRelacionado.docRel != null) oCommand.Parameters.AddWithValue("@GRDR_DocumentoDescripcion", oGuiaRemisionDocumentoRelacionado.docRel);
                if (oGuiaRemisionDocumentoRelacionado.rucEmisorDocumentoRelacionado != null) oCommand.Parameters.AddWithValue("@GRDR_RucEmisorDocumentoRelacionado", oGuiaRemisionDocumentoRelacionado.rucEmisorDocumentoRelacionado);


                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
