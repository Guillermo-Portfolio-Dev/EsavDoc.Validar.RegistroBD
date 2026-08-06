using EsavDoc.Validar.BD.Be.Factura;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaDocumentoAdicional
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaDocumentoAdicional oFacturaDocumentoAdicional)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaDocumentoAdicional_Guardar", oConnection, transaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFacturaDocumentoAdicional.accion);
                if (oFacturaDocumentoAdicional.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFacturaDocumentoAdicional.IdEmisor);
                if (oFacturaDocumentoAdicional.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFacturaDocumentoAdicional.serie);
                if (oFacturaDocumentoAdicional.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFacturaDocumentoAdicional.numero);
                if (oFacturaDocumentoAdicional.idDocAdi != null) oCommand.Parameters.AddWithValue("@FDAd_DocumentTypeCode", oFacturaDocumentoAdicional.idDocAdi);
                if (oFacturaDocumentoAdicional.docAdi != null) oCommand.Parameters.AddWithValue("@FDAd_ID", oFacturaDocumentoAdicional.docAdi);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
