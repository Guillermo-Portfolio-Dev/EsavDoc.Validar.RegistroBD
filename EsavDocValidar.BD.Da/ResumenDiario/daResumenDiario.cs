using EsavDoc.Validar.BD.Be.ResumenDiario;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.ResumenDiario
{
    public class daResumenDiario
    {
        public bool Guardar(SqlConnection oConnection, beResumenDiario oResumenDiario, out string Numero)
        {
            bool TransaccionCorrecta = true;

            Numero = "";

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_ResumenDiario_Guardar", oConnection))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oResumenDiario.Accion);
                if (oResumenDiario.vUbl != null) oCommand.Parameters.AddWithValue("@RDia_UblVersionId", oResumenDiario.vUbl);
                if (oResumenDiario.vCustomID != null) oCommand.Parameters.AddWithValue("@RDia_CustomizationID", oResumenDiario.vCustomID);
                //if (oResumenDiario.fechaEmision != rngMax) oCommand.Parameters.AddWithValue("@RDia_FechaEmision", oResumenDiario.fechaEmision);
                if (oResumenDiario.fechaEmision != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaEmision = DateTime.ParseExact(oResumenDiario.fechaEmision + ' ' + oResumenDiario.horaBaja, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@RDia_FechaEmision", fechaEmision);
                }
                //if (oResumenDiario.FechaDocumento != rngMax.Date) oCommand.Parameters.AddWithValue("@RDia_FechaDocumento", oResumenDiario.FechaDocumento);
                if (oResumenDiario.FechaDocumento != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime FechaEmisionDocumentos = DateTime.ParseExact(oResumenDiario.FechaDocumento, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@RDia_FechaDocumento", FechaEmisionDocumentos);
                }
                if (oResumenDiario.serie != null) oCommand.Parameters.AddWithValue("@Seri_IdSerie", oResumenDiario.serie);
                oCommand.Parameters.AddWithValue("@RDia_Numero", oResumenDiario.numero).Direction = ParameterDirection.InputOutput;
                if (oResumenDiario.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Ca01_Id", oResumenDiario.tipoDocEmision);
                if (oResumenDiario.rucEmisor != null) oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oResumenDiario.rucEmisor);
                if (oResumenDiario.Ticket != null) oCommand.Parameters.AddWithValue("@RDia_Ticket", oResumenDiario.Ticket);
                if (oResumenDiario.usuario != null) oCommand.Parameters.AddWithValue("@RDia_Usuario", oResumenDiario.usuario);
                //if (oResumenDiario.Fecha != rngMax) oCommand.Parameters.AddWithValue("@RDia_Fecha", oResumenDiario.Fecha);
                if (oResumenDiario.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime Fecha = DateTime.ParseExact(oResumenDiario.Fecha, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@RDia_Fecha", Fecha);
                }
                if (oResumenDiario.Ip != null) oCommand.Parameters.AddWithValue("@RDia_Ip", oResumenDiario.Ip);


                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Numero = oCommand.Parameters["@RDia_Numero"].Value.ToString();

                TransaccionCorrecta = FilasAfectadas > 0;
            }
            return TransaccionCorrecta;
        }
    }
}
