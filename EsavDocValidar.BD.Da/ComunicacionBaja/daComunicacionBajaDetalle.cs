using EsavDoc.Validar.BD.Be.ComunicacionBaja;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.ComunicacionBaja
{
    public class daComunicacionBajaDetalle
    {
        public bool Guardar(SqlConnection oConnection, beComunicacionBajaDetalle oComunicacionBajaDetalle)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_ComunicacionBajaDetalle_Guardar", oConnection))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oComunicacionBajaDetalle.Accion);
                oCommand.Parameters.AddWithValue("@CBaj_IdEmisor", oComunicacionBajaDetalle.rucEmisor);
                oCommand.Parameters.AddWithValue("@Ca01_Id", oComunicacionBajaDetalle.Ca01_Id);
                oCommand.Parameters.AddWithValue("@CBaj_Serie", oComunicacionBajaDetalle.SerieCabecera);
                oCommand.Parameters.AddWithValue("@CBaj_Numero", oComunicacionBajaDetalle.NumeroCabecera);
                oCommand.Parameters.AddWithValue("@Ca01_IdDocumento", oComunicacionBajaDetalle.codigoTipoDocElec);
                oCommand.Parameters.AddWithValue("@CBDe_Serie", oComunicacionBajaDetalle.serie);
                oCommand.Parameters.AddWithValue("@CBDe_Numero", oComunicacionBajaDetalle.numero);
                if (oComunicacionBajaDetalle.motivoBaja != null) oCommand.Parameters.AddWithValue("@CBDe_Motivo", oComunicacionBajaDetalle.motivoBaja);
                if (oComunicacionBajaDetalle.usuario != null) oCommand.Parameters.AddWithValue("@CBDe_Usuario", oComunicacionBajaDetalle.usuario);
                //if (oComunicacionBajaDetalle.Fecha != rngMax) oCommand.Parameters.AddWithValue("@CBDe_Fecha", oComunicacionBajaDetalle.Fecha);
                if (oComunicacionBajaDetalle.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime Fecha = DateTime.ParseExact(oComunicacionBajaDetalle.Fecha, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@CBDe_Fecha", Fecha);
                }
                oCommand.Parameters.AddWithValue("@CBDe_Ip", ".1");

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas == -1) TransaccionCorrecta = false;
            }
            return TransaccionCorrecta;
        }
    }
}
