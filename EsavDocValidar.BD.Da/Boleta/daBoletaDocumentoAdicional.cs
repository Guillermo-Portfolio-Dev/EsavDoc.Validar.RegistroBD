using EsavDoc.Validar.BD.Be.Boleta;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Boleta
{
    public class daBoletaDocumentoAdicional
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction sqlTransaction, beBoletaDocumentoAdicional oBoletaDocumentoAdicional)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_BoletaDocumentoAdicional_Guardar", oConnection, sqlTransaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oBoletaDocumentoAdicional.accion);
                if (oBoletaDocumentoAdicional.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oBoletaDocumentoAdicional.IdEmisor);
                if (oBoletaDocumentoAdicional.serie != null) oCommand.Parameters.AddWithValue("@Serie", oBoletaDocumentoAdicional.serie);
                if (oBoletaDocumentoAdicional.numero != null) oCommand.Parameters.AddWithValue("@Numero", oBoletaDocumentoAdicional.numero);
                if (oBoletaDocumentoAdicional.idDocAdi != null) oCommand.Parameters.AddWithValue("@BDAd_DocumentTypeCode", oBoletaDocumentoAdicional.docAdi);
                if (oBoletaDocumentoAdicional.docAdi != null) oCommand.Parameters.AddWithValue("@BDAd_ID", oBoletaDocumentoAdicional.docAdi);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
