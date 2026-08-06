using EsavDoc.Validar.BD.Be.NotaCredito;
using System;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.NotaCredito
{
    public class daNotaCreditoFormaPagoCuota
    {
        public bool Guardar(SqlConnection oConnection, beNotaCreditoFormaPagoCuota oNotaCreditoFormaPagoCuota)
        {
            //OutIdDetalle = 0;
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoFormaPagoCuotas_Guardar", oConnection))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoFormaPagoCuota.accion);
                if (oNotaCreditoFormaPagoCuota.IdEmisor != null) oCommand.Parameters.AddWithValue("@NCre_IdEmisor", oNotaCreditoFormaPagoCuota.IdEmisor);
                if (oNotaCreditoFormaPagoCuota.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoFormaPagoCuota.serie);
                if (oNotaCreditoFormaPagoCuota.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoFormaPagoCuota.numero);
                //oCommand.Parameters.AddWithValue("@NCre_IdNotaCredito", oNotaCreditoDetalle.IdNotaCredito);
                //oCommand.Parameters.AddWithValue("@FDet_IdDetalle", oNotaCreditoDetalle.IdDetalle).Direction = ParameterDirection.InputOutput;
                if (oNotaCreditoFormaPagoCuota.IdCuota != null) oCommand.Parameters.AddWithValue("@NCre_IdCuota", oNotaCreditoFormaPagoCuota.IdCuota);
                if (oNotaCreditoFormaPagoCuota.MontoPagoCuota > 0) oCommand.Parameters.AddWithValue("@NCre_MontoPagoCuota ", oNotaCreditoFormaPagoCuota.MontoPagoCuota);
                if (oNotaCreditoFormaPagoCuota.FechaPagoCuota != rngMax.ToString("dd-MM-yyyy HH:mm:ss")) oCommand.Parameters.AddWithValue("@NCre_FechaPagoCuota", Convert.ToDateTime(oNotaCreditoFormaPagoCuota.FechaPagoCuota));

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                if (FilasAfectadas != -1)
                {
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
