using EsavDoc.Validar.BD.Be.Factura;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaDetalleTransporteCarga
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaDetalleTransporteCarga oFacturaDetalleTransporteCarga)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaDetalleTransporteCarga_Guardar", oConnection,transaction))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFacturaDetalleTransporteCarga.Accion);
                if (oFacturaDetalleTransporteCarga.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oFacturaDetalleTransporteCarga.IdEmisor);
                if (oFacturaDetalleTransporteCarga.Serie != null) oCommand.Parameters.AddWithValue("@Serie", oFacturaDetalleTransporteCarga.Serie);
                if (oFacturaDetalleTransporteCarga.Numero != null) oCommand.Parameters.AddWithValue("@Numero", oFacturaDetalleTransporteCarga.Numero);
                if (oFacturaDetalleTransporteCarga.indexDTC != null) oCommand.Parameters.AddWithValue("@FDet_ID", oFacturaDetalleTransporteCarga.indexDTC);

                if (oFacturaDetalleTransporteCarga.ubigeoOrigenDTC != null) oCommand.Parameters.AddWithValue("@TCar_UbigeoOrigen", oFacturaDetalleTransporteCarga.ubigeoOrigenDTC);
                if (oFacturaDetalleTransporteCarga.direccionOrigenDTC != null) oCommand.Parameters.AddWithValue("@TCar_DireccionOrigen", oFacturaDetalleTransporteCarga.direccionOrigenDTC);
                if (oFacturaDetalleTransporteCarga.ubigeoDestinoDTC != null) oCommand.Parameters.AddWithValue("@TCar_UbigeoDestino", oFacturaDetalleTransporteCarga.ubigeoDestinoDTC);
                if (oFacturaDetalleTransporteCarga.direccionDestinoDTC != null) oCommand.Parameters.AddWithValue("@TCar_DireccionDestino", oFacturaDetalleTransporteCarga.direccionDestinoDTC);
                if (oFacturaDetalleTransporteCarga.detalleViajeDTC != null) oCommand.Parameters.AddWithValue("@TCar_DetalleViaje", oFacturaDetalleTransporteCarga.detalleViajeDTC);
                if (oFacturaDetalleTransporteCarga.tipoValorReferencialSTDTC != null) oCommand.Parameters.AddWithValue("@TCar_TipoValorReferencialST", oFacturaDetalleTransporteCarga.tipoValorReferencialSTDTC);
                if (oFacturaDetalleTransporteCarga.valorReferencialSTDTC != 0) oCommand.Parameters.AddWithValue("@TCar_ValorReferencialST", oFacturaDetalleTransporteCarga.valorReferencialSTDTC);
                if (oFacturaDetalleTransporteCarga.monedaValorReferencialSTDTC != null) oCommand.Parameters.AddWithValue("@TCar_MonedaValorReferencialST", oFacturaDetalleTransporteCarga.monedaValorReferencialSTDTC);
                if (oFacturaDetalleTransporteCarga.tipoValorReferencialCEDTC != null) oCommand.Parameters.AddWithValue("@TCar_TipoValorReferencialCE", oFacturaDetalleTransporteCarga.tipoValorReferencialCEDTC);
                if (oFacturaDetalleTransporteCarga.valorReferencialCEDTC != 0) oCommand.Parameters.AddWithValue("@TCar_ValorReferencialCE", oFacturaDetalleTransporteCarga.valorReferencialCEDTC);
                if (oFacturaDetalleTransporteCarga.monedaValorReferencialCEDTC != null) oCommand.Parameters.AddWithValue("@TCar_MonedaValorReferencialCE", oFacturaDetalleTransporteCarga.monedaValorReferencialCEDTC);
                if (oFacturaDetalleTransporteCarga.tipoValorReferencialCUNDTC != null) oCommand.Parameters.AddWithValue("@TCar_TipoValorReferencialCUN", oFacturaDetalleTransporteCarga.tipoValorReferencialCUNDTC);
                if (oFacturaDetalleTransporteCarga.valorReferencialCUNDTC != 0) oCommand.Parameters.AddWithValue("@TCar_ValorReferencialCUN", oFacturaDetalleTransporteCarga.valorReferencialCUNDTC);
                if (oFacturaDetalleTransporteCarga.monedaValorReferencialCUNDTC != null) oCommand.Parameters.AddWithValue("@TCar_MonedaValorReferencialCUN", oFacturaDetalleTransporteCarga.monedaValorReferencialCUNDTC);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas == -1) TransaccionCorrecta = false;

            }
            return TransaccionCorrecta;
        }
    }
}
