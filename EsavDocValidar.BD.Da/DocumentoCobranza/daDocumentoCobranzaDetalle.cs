using EsavDoc.Validar.BD.Be.DocumentoCobranza;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.DocumentoCobranza
{
    public class daDocumentoCobranzaDetalle
    {
        public bool Guardar(SqlConnection oConnection, beDocumentoCobranzaDetalle oDocumentoCobranzaDetalle)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_DocumentoCobranzaDetalle_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oDocumentoCobranzaDetalle.accion);
                if (oDocumentoCobranzaDetalle.IdEmisor != null) oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oDocumentoCobranzaDetalle.IdEmisor);
                if (oDocumentoCobranzaDetalle.Serie != null) oCommand.Parameters.AddWithValue("@Seri_IdSerie", oDocumentoCobranzaDetalle.Serie);
                if (oDocumentoCobranzaDetalle.Numero != null) oCommand.Parameters.AddWithValue("@DCob_Numero", oDocumentoCobranzaDetalle.Numero);
                if (oDocumentoCobranzaDetalle.index != null) oCommand.Parameters.AddWithValue("@DCDe_NroItem", oDocumentoCobranzaDetalle.index);
                if (oDocumentoCobranzaDetalle.codigo != null) oCommand.Parameters.AddWithValue("@DCDe_Codigo", oDocumentoCobranzaDetalle.codigo);
                if (oDocumentoCobranzaDetalle.unidadMedida != null) oCommand.Parameters.AddWithValue("@Ca03_Id", oDocumentoCobranzaDetalle.unidadMedida);
                if (oDocumentoCobranzaDetalle.descripcion != null) oCommand.Parameters.AddWithValue("@DCDe_Descripcion", oDocumentoCobranzaDetalle.descripcion);
                if (oDocumentoCobranzaDetalle.cantidad != 0) oCommand.Parameters.AddWithValue("@DCDe_Cantidad", oDocumentoCobranzaDetalle.cantidad);
                if (oDocumentoCobranzaDetalle.valorUnitario != 0) oCommand.Parameters.AddWithValue("@DCDe_ValorUnitario", oDocumentoCobranzaDetalle.valorUnitario);
                if (oDocumentoCobranzaDetalle.precioUnitario != 0) oCommand.Parameters.AddWithValue("@DCDe_PrecioUnitario", oDocumentoCobranzaDetalle.precioUnitario);
                if (oDocumentoCobranzaDetalle.igv != 0) oCommand.Parameters.AddWithValue("@DCDe_Igv", oDocumentoCobranzaDetalle.igv);
                if (oDocumentoCobranzaDetalle.graExoIna != null) oCommand.Parameters.AddWithValue("@DCDe_TipoIgv", oDocumentoCobranzaDetalle.graExoIna);
                if (oDocumentoCobranzaDetalle.isc != 0) oCommand.Parameters.AddWithValue("@DCDe_Isc", oDocumentoCobranzaDetalle.isc);
                if (oDocumentoCobranzaDetalle.codigoTipoISC != null) oCommand.Parameters.AddWithValue("@DCDe_TipoIsc", oDocumentoCobranzaDetalle.codigoTipoISC);
                if (oDocumentoCobranzaDetalle.otrosTributosDetalle != 0) oCommand.Parameters.AddWithValue("@DCDe_Oth", oDocumentoCobranzaDetalle.otrosTributosDetalle);
                if (oDocumentoCobranzaDetalle.TipoOth != null) oCommand.Parameters.AddWithValue("@DCDe_TipoOth", oDocumentoCobranzaDetalle.TipoOth);
                if (oDocumentoCobranzaDetalle.otrosCargosDetalle != 0) oCommand.Parameters.AddWithValue("@DCDe_OtroCargo", oDocumentoCobranzaDetalle.otrosCargosDetalle);
                if (oDocumentoCobranzaDetalle.descuento != 0) oCommand.Parameters.AddWithValue("@DCDe_Descuento", oDocumentoCobranzaDetalle.descuento);
                if (oDocumentoCobranzaDetalle.baseImponible != 0) oCommand.Parameters.AddWithValue("@DCDe_BaseImponible", oDocumentoCobranzaDetalle.baseImponible);
                if (oDocumentoCobranzaDetalle.baseImponible != 0) oCommand.Parameters.AddWithValue("@DCDe_ValorVenta", oDocumentoCobranzaDetalle.baseImponible);
                if (oDocumentoCobranzaDetalle.importeTotalItem != 0) oCommand.Parameters.AddWithValue("@DCDe_PrecioVenta", oDocumentoCobranzaDetalle.importeTotalItem);
                //if (oDocumentoCobranzaDetalle.codigoGravExoIna != null) oCommand.Parameters.AddWithValue("@DCDe_CodigoGravExoIna", oDocumentoCobranzaDetalle.codigoGravExoIna);
                //if (oDocumentoCobranzaDetalle.graExoIna != null) oCommand.Parameters.AddWithValue("@DCDe_GravExoIna", oDocumentoCobranzaDetalle.graExoIna);
                //if (oDocumentoCobranzaDetalle.importeTotalItem != 0) oCommand.Parameters.AddWithValue("@DCDe_ImporteTotalItem", oDocumentoCobranzaDetalle.importeTotalItem);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas == -1)
                {
                    TransaccionCorrecta = false;
                }
            }
            return TransaccionCorrecta;
        }
    }
}
