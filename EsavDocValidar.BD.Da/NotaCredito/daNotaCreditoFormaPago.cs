using EsavDoc.Validar.BD.Be.NotaCredito;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.NotaCredito
{
    public class daNotaCreditoFormaPago
    {
        public bool Guardar(SqlConnection oConnection, beNotaCreditoFormaPago oNotaCreditoFormaPago)
        {
            //OutIdDetalle = 0;
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoFormaPago_Guardar", oConnection))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoFormaPago.accion);
                if (oNotaCreditoFormaPago.IdEmisor != null) oCommand.Parameters.AddWithValue("@NCre_IdEmisor", oNotaCreditoFormaPago.IdEmisor);
                if (oNotaCreditoFormaPago.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoFormaPago.serie);
                if (oNotaCreditoFormaPago.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoFormaPago.numero);
                //oCommand.Parameters.AddWithValue("@Fact_IdNotaCredito", oNotaCreditoDetalle.IdNotaCredito);
                //oCommand.Parameters.AddWithValue("@FDet_IdDetalle", oNotaCreditoDetalle.IdDetalle).Direction = ParameterDirection.InputOutput;
                if (oNotaCreditoFormaPago.FormaPago != null) oCommand.Parameters.AddWithValue("@NCre_FormaPago", oNotaCreditoFormaPago.FormaPago);
                if (oNotaCreditoFormaPago.MontoPendientePago >= 0) oCommand.Parameters.AddWithValue("@NCre_MontoPendientePago ", oNotaCreditoFormaPago.MontoPendientePago);
                if (oNotaCreditoFormaPago.FechaPago != rngMax.ToString("dd-MM-yyyy HH:mm:ss"))
                {
                    // Convertimos el string a un objeto DateTime real usando el formato exacto
                    DateTime fechaReal = DateTime.ParseExact(oNotaCreditoFormaPago.FechaPago, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);

                    // Pasamos el objeto DateTime, NO el string
                    oCommand.Parameters.Add("@NCre_FechaPago", SqlDbType.DateTime).Value = fechaReal;
                }
                oCommand.Parameters.AddWithValue("@NCre_PagoCuotas", (oNotaCreditoFormaPago.PagoCuotas ? 1 : 0));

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
