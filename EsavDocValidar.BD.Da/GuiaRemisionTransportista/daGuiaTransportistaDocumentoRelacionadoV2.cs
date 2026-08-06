using EsavDoc.Validar.BD.Be.GuiaRemision;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.GuiaRemisionTransportista
{
    public class daGuiaTransportistaDocumentoRelacionadoV2
    {
        public bool Guardar(SqlConnection oConnection, string IdEmisor, GuiaRemisionDocumentoRelacionado oGuiaRemisionDocumentoRelacionado)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionTransportistaDocumentoRelacionado_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", IdEmisor);
                if (oGuiaRemisionDocumentoRelacionado.serie != null) oCommand.Parameters.AddWithValue("@Serie", oGuiaRemisionDocumentoRelacionado.serie);
                if (oGuiaRemisionDocumentoRelacionado.numero != 0) oCommand.Parameters.AddWithValue("@Numero", oGuiaRemisionDocumentoRelacionado.numero);
                //oCommand.Parameters.AddWithValue("@GRem_IdGuiaRemision", oGuiaRemisionDocumentoRelacionado.IdGuiaRemision);
                //if (oGuiaRemisionDocumentoRelacionado.IdDocumentoRelacionado != 0) oCommand.Parameters.AddWithValue("@GRDR_IdDocumentoRelacionado", oGuiaRemisionDocumentoRelacionado.IdDocumentoRelacionado);
                if (oGuiaRemisionDocumentoRelacionado.itemDocRel != 0) oCommand.Parameters.AddWithValue("@GTDR_Index", oGuiaRemisionDocumentoRelacionado.itemDocRel);
                if (oGuiaRemisionDocumentoRelacionado.codigoDocRel != null) oCommand.Parameters.AddWithValue("@Ca21_IdDocumentoRelacionado", oGuiaRemisionDocumentoRelacionado.codigoDocRel);
                if (oGuiaRemisionDocumentoRelacionado.nroDocRel != null) oCommand.Parameters.AddWithValue("@GTDR_NroDocumentoRelacionado", oGuiaRemisionDocumentoRelacionado.nroDocRel);
                if (oGuiaRemisionDocumentoRelacionado.docRel != null) oCommand.Parameters.AddWithValue("@GTDR_DocumentoDescripcion", oGuiaRemisionDocumentoRelacionado.docRel);
                if (oGuiaRemisionDocumentoRelacionado.rucEmisor != null) oCommand.Parameters.AddWithValue("@GTDR_RucEmisorDocumentoRelacionado", oGuiaRemisionDocumentoRelacionado.rucEmisor);
                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }

    }
}
