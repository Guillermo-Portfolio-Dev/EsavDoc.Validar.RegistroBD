using EsavDoc.Validar.BD.Be.Factura;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.Factura
{
    public class daFacturaFormaPago
    {
        public bool Guardar(SqlConnection oConnection, SqlTransaction transaction, beFacturaFormaPago oFacturaFormaPago)
        {
            //OutIdDetalle = 0;
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_FacturaFormaPago_Guardar", oConnection, transaction))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oFacturaFormaPago.accion);
                if (oFacturaFormaPago.IdEmisor != null) oCommand.Parameters.AddWithValue("@Fact_IdEmisor", oFacturaFormaPago.IdEmisor);
                if (oFacturaFormaPago.serie != null) oCommand.Parameters.AddWithValue("@Serie", oFacturaFormaPago.serie);
                if (oFacturaFormaPago.numero != null) oCommand.Parameters.AddWithValue("@Numero", oFacturaFormaPago.numero);
                //oCommand.Parameters.AddWithValue("@Fact_IdFactura", oFacturaDetalle.IdFactura);
                //oCommand.Parameters.AddWithValue("@FDet_IdDetalle", oFacturaDetalle.IdDetalle).Direction = ParameterDirection.InputOutput;
                if (oFacturaFormaPago.FormaPago != null) oCommand.Parameters.AddWithValue("@Fact_FormaPago", oFacturaFormaPago.FormaPago);
                if (oFacturaFormaPago.MontoPendientePago >= 0) oCommand.Parameters.AddWithValue("@Fact_MontoPendientePago ", oFacturaFormaPago.MontoPendientePago);
                //if (oFacturaFormaPago.FechaPago != rngMax.ToString("dd-MM-yyyy HH:mm:ss")) oCommand.Parameters.AddWithValue("@Fact_FechaPago", oFacturaFormaPago.FechaPago);
                if (oFacturaFormaPago.FechaPago != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fecha = DateTime.ParseExact(oFacturaFormaPago.FechaPago, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@Fact_FechaPago", fecha);
                }
                oCommand.Parameters.AddWithValue("@Fact_PagoCuotas", (oFacturaFormaPago.PagoCuotas ? 1 : 0));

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
