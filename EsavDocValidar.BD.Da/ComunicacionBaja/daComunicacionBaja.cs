using EsavDoc.Validar.BD.Be.ComunicacionBaja;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.ComunicacionBaja
{
    public class daComunicacionBaja
    {
        public bool Guardar(SqlConnection oConnection, beComunicacionBaja oComunicacionBaja, string TipoReferencia, out string OutNumeroComunicacionBaja)
        {
            bool TransaccionCorrecta = true;
            OutNumeroComunicacionBaja = "";
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_ComunicacionBaja_Guardar", oConnection))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oComunicacionBaja.Accion);
                oCommand.Parameters.AddWithValue("@CBaj_VersionUBL", oComunicacionBaja.vUbl);
                oCommand.Parameters.AddWithValue("@CBaj_Customization", oComunicacionBaja.vCustomID);
                oCommand.Parameters.AddWithValue("@CBaj_Serie", oComunicacionBaja.serie);
                oCommand.Parameters.AddWithValue("@CBaj_TipoDocumento", oComunicacionBaja.tipoDocEmision);
                //oCommand.Parameters.AddWithValue("@CBaj_Numero", oComunicacionBaja.numero);
                //oCommand.Parameters.AddWithValue("@tipoDocRef", TipoReferencia);
                //if (oComunicacionBaja.fechaEmision != rngMax) oCommand.Parameters.AddWithValue("@CBaj_FechaEmision", oComunicacionBaja.fechaEmision);
                if (oComunicacionBaja.fechaEmision != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaEmision = DateTime.ParseExact(oComunicacionBaja.fechaEmision + ' ' + oComunicacionBaja.horaBaja, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@CBaj_FechaEmision", fechaEmision);
                }
                //if (oComunicacionBaja.FechaEmisionDocumentos != rngMax) oCommand.Parameters.AddWithValue("@CBaj_FechaEmisionDocumentos", oComunicacionBaja.FechaEmisionDocumentos);
                if (oComunicacionBaja.FechaEmisionDocumentos != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime FechaEmisionDocumentos = DateTime.ParseExact(oComunicacionBaja.FechaEmisionDocumentos, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@CBaj_FechaEmisionDocumentos", FechaEmisionDocumentos);
                }
                if (oComunicacionBaja.rucEmisor != null) oCommand.Parameters.AddWithValue("@CBaj_IdEmisor", oComunicacionBaja.rucEmisor);
                if (oComunicacionBaja.usuario != null) oCommand.Parameters.AddWithValue("@CBaj_Usuario", oComunicacionBaja.usuario);
                if (oComunicacionBaja.usuario != null) oCommand.Parameters.AddWithValue("@CBaj_UsuarioProceso", oComunicacionBaja.usuario);
                //if (oComunicacionBaja.Fecha != rngMax) oCommand.Parameters.AddWithValue("@CBaj_Fecha", oComunicacionBaja.Fecha);
                if (oComunicacionBaja.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime Fecha = DateTime.ParseExact(oComunicacionBaja.Fecha, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@CBaj_Fecha", Fecha);
                }
                oCommand.Parameters.AddWithValue("@CBaj_Ip", ".1");

                oCommand.Parameters.Add("@CBaj_Numero", SqlDbType.Int, 8).Direction = ParameterDirection.Output;

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                if (FilasAfectadas != -1)
                {
                    OutNumeroComunicacionBaja = int.Parse(oCommand.Parameters["@CBaj_Numero"].Value.ToString()).ToString();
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
