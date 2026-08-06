using EsavDoc.Validar.BD.Be.Boleta;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoletaDocumentoDespacho
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction sqlTransaction, beBoletaDocumentoDespacho oBoletaDocumentoDespacho)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaDocumentoDespacho_Guardar", oConnection, sqlTransaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oBoletaDocumentoDespacho.accion);
                if (oBoletaDocumentoDespacho.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoletaDocumentoDespacho.IdEmisor);
                if (oBoletaDocumentoDespacho.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoletaDocumentoDespacho.serie);
                if (oBoletaDocumentoDespacho.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoletaDocumentoDespacho.numero);
                if (oBoletaDocumentoDespacho.docRel != null) oCommand.Parameters.AddWithValue("@BDDe_ID", oBoletaDocumentoDespacho.docRel);
                if (oBoletaDocumentoDespacho.idDocRel != null) oCommand.Parameters.AddWithValue("@BDDe_DocumentTypeCode", oBoletaDocumentoDespacho.idDocRel);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
