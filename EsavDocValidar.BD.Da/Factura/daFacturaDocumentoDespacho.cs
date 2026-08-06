using EsavDoc.Validar.BD.Be.Factura;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaDocumentoDespacho
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaDocumentoDespacho oFacturaDocumentoDespacho)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaDocumentoDespacho_Guardar", oConnection, transaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFacturaDocumentoDespacho.accion);
                if (oFacturaDocumentoDespacho.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFacturaDocumentoDespacho.IdEmisor);
                if (oFacturaDocumentoDespacho.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFacturaDocumentoDespacho.serie);
                if (oFacturaDocumentoDespacho.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFacturaDocumentoDespacho.numero);
                //if (oFacturaDocumentoDespacho.IdFactura != 0) oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFacturaDocumentoDespacho.IdFactura);
                if (oFacturaDocumentoDespacho.docRel != null) oCommand.Parameters.AddWithValue("@FDDe_ID", oFacturaDocumentoDespacho.docRel);
                if (oFacturaDocumentoDespacho.idDocRel != null) oCommand.Parameters.AddWithValue("@FDDe_DocumentTypeCode", oFacturaDocumentoDespacho.idDocRel);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
