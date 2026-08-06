using EsavDoc.Validar.BD.Be.Factura;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaFormaPagoCuota
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaFormaPagoCuota oFacturaFormaPagoCuota)
        {
            //OutIdDetalle = 0;
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaFormaPagoCuotas_Guardar", oConnection, transaction))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFacturaFormaPagoCuota.accion);
                if (oFacturaFormaPagoCuota.IdEmisor != null) oCommand.Parameters.AddWithValue("@Fact_IdEmisor", oFacturaFormaPagoCuota.IdEmisor);
                if (oFacturaFormaPagoCuota.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFacturaFormaPagoCuota.serie);
                if (oFacturaFormaPagoCuota.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFacturaFormaPagoCuota.numero);
                //oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFacturaDetalle.IdFactura);
                //oCommand.Parameters.AddWithValue("@FDet_IdDetalle", oFacturaDetalle.IdDetalle).Direction = ParameterDirection.InputOutput;
                if (oFacturaFormaPagoCuota.IdCuota != null) oCommand.Parameters.AddWithValue("@Fact_IdCuota", oFacturaFormaPagoCuota.IdCuota);
                if (oFacturaFormaPagoCuota.MontoPagoCuota > 0) oCommand.Parameters.AddWithValue("@Fact_MontoPagoCuota ", oFacturaFormaPagoCuota.MontoPagoCuota);
                //if (oFacturaFormaPagoCuota.FechaPagoCuota != rngMax.ToString("dd-MM-yyyy HH:mm:ss")) oCommand.Parameters.AddWithValue("@Fact_FechaPagoCuota", oFacturaFormaPagoCuota.FechaPagoCuota);
                if (oFacturaFormaPagoCuota.FechaPagoCuota != rngMax.ToString("dd-MM-yyyy HH:mm:ss"))
                {
                    DateTime fecha = DateTime.ParseExact(oFacturaFormaPagoCuota.FechaPagoCuota, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@Fact_FechaPagoCuota", fecha);
                }

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas != -1)
                {
                    //OutIdDetalle = int.Parse(oCommand.Parameters["@FDet_IdDetalle"].Value.ToString());
                }
                else
                {
                    TransaccionCorrecta = false;
                }
            }
            return TransaccionCorrecta;
        }
    }
}
