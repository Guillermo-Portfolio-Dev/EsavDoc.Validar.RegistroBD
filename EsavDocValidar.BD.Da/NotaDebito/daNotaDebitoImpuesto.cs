using EsavDoc.Validar.BD.Be.NotaDebito;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.NotaDebito
{
    public class daNotaDebitoImpuesto
    {
        public bool Guardar(SqlConnection oConnection, beNotaDebitoImpuesto oNotaDebitoImpuesto)
        {
            bool TransaccionCorrecta = true;
            DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;
            if (oNotaDebitoImpuesto.nameIGV == "IGV" && oNotaDebitoImpuesto.tExonerada == 0 && oNotaDebitoImpuesto.tExportacion == 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoImpuesto.accion);
                    if (oNotaDebitoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoImpuesto.IdEmisor);
                    if (oNotaDebitoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoImpuesto.serie);
                    if (oNotaDebitoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoImpuesto.numero);
                    if (oNotaDebitoImpuesto.tipoIGV != null) oCommand.Parameters.AddWithValue("@NDIm_Tipo", oNotaDebitoImpuesto.tipoIGV);
                    if (oNotaDebitoImpuesto.nameIGV != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_Name", oNotaDebitoImpuesto.nameIGV);
                    if (oNotaDebitoImpuesto.codeIGV != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxTypeCode", oNotaDebitoImpuesto.codeIGV);
                    if (oNotaDebitoImpuesto.tIgv != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount", oNotaDebitoImpuesto.tIgv);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaDebitoImpuesto.Ca02_TaxAmount);
                    if (oNotaDebitoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.idIGV != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.idIGV);
                    if (oNotaDebitoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NDIm_Usuario", oNotaDebitoImpuesto.usuario);
                    if (oNotaDebitoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaDebitoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NDIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NDIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NDIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaDebitoImpuesto.nameGravada == "GRAVADO" && oNotaDebitoImpuesto.tGravada > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoImpuesto.accion);
                    if (oNotaDebitoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoImpuesto.IdEmisor);
                    if (oNotaDebitoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoImpuesto.serie);
                    if (oNotaDebitoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoImpuesto.numero);
                    if (oNotaDebitoImpuesto.tipoGravada != null) oCommand.Parameters.AddWithValue("@NDIm_Tipo", oNotaDebitoImpuesto.tipoGravada);
                    if (oNotaDebitoImpuesto.nameGravada != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_Name", oNotaDebitoImpuesto.nameGravada);
                    /*if (oNotaDebitoImpuesto.codigotGravada != null)*/
                    oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxTypeCode", "");
                    if (oNotaDebitoImpuesto.tGravada != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount", oNotaDebitoImpuesto.tGravada);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaDebitoImpuesto.Ca02_TaxAmount);
                    if (oNotaDebitoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.codigotGravada != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.codigotGravada);
                    if (oNotaDebitoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NDIm_Usuario", oNotaDebitoImpuesto.usuario);
                    if (oNotaDebitoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaDebitoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NDIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NDIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NDIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaDebitoImpuesto.tInafecta > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoImpuesto.accion);
                    if (oNotaDebitoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoImpuesto.IdEmisor);
                    if (oNotaDebitoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoImpuesto.serie);
                    if (oNotaDebitoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoImpuesto.numero);
                    if (oNotaDebitoImpuesto.tipoInafecta != null) oCommand.Parameters.AddWithValue("@NDIm_Tipo", oNotaDebitoImpuesto.tipoInafecta);
                    if (oNotaDebitoImpuesto.nameInafecta != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_Name", oNotaDebitoImpuesto.nameInafecta);
                    /*if (oNotaDebitoImpuesto.codigotGravada != null)*/
                    oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxTypeCode", "");
                    if (oNotaDebitoImpuesto.tInafecta != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount", oNotaDebitoImpuesto.tInafecta);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaDebitoImpuesto.Ca02_TaxAmount);
                    if (oNotaDebitoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.codigotInafecta != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.codigotInafecta);
                    if (oNotaDebitoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NDIm_Usuario", oNotaDebitoImpuesto.usuario);
                    if (oNotaDebitoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaDebitoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NDIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NDIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NDIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaDebitoImpuesto.tGratuita > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoImpuesto.accion);
                    if (oNotaDebitoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoImpuesto.IdEmisor);
                    if (oNotaDebitoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoImpuesto.serie);
                    if (oNotaDebitoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoImpuesto.numero);
                    if (oNotaDebitoImpuesto.tipoGratuita != null) oCommand.Parameters.AddWithValue("@NDIm_Tipo", oNotaDebitoImpuesto.tipoGratuita);
                    if (oNotaDebitoImpuesto.nameGratuita != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_Name", oNotaDebitoImpuesto.nameGratuita);
                    /*if (oNotaDebitoImpuesto.codigotGratuita != null)*/
                    oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxTypeCode", "");
                    if (oNotaDebitoImpuesto.tGratuita != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount", oNotaDebitoImpuesto.tGratuita);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaDebitoImpuesto.Ca02_TaxAmount);
                    if (oNotaDebitoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.codigotGratuita != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.codigotGratuita);
                    if (oNotaDebitoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NDIm_Usuario", oNotaDebitoImpuesto.usuario);
                    if (oNotaDebitoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaDebitoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NDIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NDIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NDIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaDebitoImpuesto.tExonerada > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoImpuesto.accion);
                    if (oNotaDebitoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoImpuesto.IdEmisor);
                    if (oNotaDebitoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoImpuesto.serie);
                    if (oNotaDebitoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoImpuesto.numero);
                    if (oNotaDebitoImpuesto.tipoExonerada != null) oCommand.Parameters.AddWithValue("@NDIm_Tipo", oNotaDebitoImpuesto.tipoExonerada);
                    if (oNotaDebitoImpuesto.nameExonerada != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_Name", oNotaDebitoImpuesto.nameExonerada);
                    if (oNotaDebitoImpuesto.codeEXO != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxTypeCode", oNotaDebitoImpuesto.codeEXO);
                    if (oNotaDebitoImpuesto.tExonerada != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount", oNotaDebitoImpuesto.tExonerada);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaDebitoImpuesto.Ca02_TaxAmount);
                    if (oNotaDebitoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.codigotExonerada != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.codigotExonerada);
                    if (oNotaDebitoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NDIm_Usuario", oNotaDebitoImpuesto.usuario);
                    if (oNotaDebitoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaDebitoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NDIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NDIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NDIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaDebitoImpuesto.tIsc > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoImpuesto.accion);
                    if (oNotaDebitoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoImpuesto.IdEmisor);
                    if (oNotaDebitoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoImpuesto.serie);
                    if (oNotaDebitoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoImpuesto.numero);
                    if (oNotaDebitoImpuesto.tipoISC != null) oCommand.Parameters.AddWithValue("@NDIm_Tipo", oNotaDebitoImpuesto.tipoISC);
                    if (oNotaDebitoImpuesto.nameISC != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_Name", oNotaDebitoImpuesto.nameISC);
                    if (oNotaDebitoImpuesto.codeISC != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxTypeCode", oNotaDebitoImpuesto.codeISC);
                    if (oNotaDebitoImpuesto.tIsc != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount", oNotaDebitoImpuesto.tIsc);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaDebitoImpuesto.Ca02_TaxAmount);
                    if (oNotaDebitoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.idISC != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.idISC);
                    if (oNotaDebitoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NDIm_Usuario", oNotaDebitoImpuesto.usuario);
                    if (oNotaDebitoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaDebitoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NDIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NDIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NDIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaDebitoImpuesto.tOtrosTributos > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoImpuesto.accion);
                    if (oNotaDebitoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoImpuesto.IdEmisor);
                    if (oNotaDebitoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoImpuesto.serie);
                    if (oNotaDebitoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoImpuesto.numero);
                    if (oNotaDebitoImpuesto.tipoOTH != null) oCommand.Parameters.AddWithValue("@NDIm_Tipo", oNotaDebitoImpuesto.tipoOTH);
                    if (oNotaDebitoImpuesto.nameOTH != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_Name", oNotaDebitoImpuesto.nameOTH);
                    if (oNotaDebitoImpuesto.codeOTH != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxTypeCode", oNotaDebitoImpuesto.codeOTH);
                    if (oNotaDebitoImpuesto.tOtrosTributos != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount", oNotaDebitoImpuesto.tOtrosTributos);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaDebitoImpuesto.Ca02_TaxAmount);
                    if (oNotaDebitoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.idOTH != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.idOTH);
                    if (oNotaDebitoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NDIm_Usuario", oNotaDebitoImpuesto.usuario);
                    if (oNotaDebitoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaDebitoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NDIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NDIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NDIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaDebitoImpuesto.tExportacion > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoImpuesto.accion);
                    if (oNotaDebitoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoImpuesto.IdEmisor);
                    if (oNotaDebitoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoImpuesto.serie);
                    if (oNotaDebitoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoImpuesto.numero);
                    if (oNotaDebitoImpuesto.tipoExportacion != null) oCommand.Parameters.AddWithValue("@NDIm_Tipo", oNotaDebitoImpuesto.tipoExportacion);
                    if (oNotaDebitoImpuesto.nameExportacion != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_Name", oNotaDebitoImpuesto.nameExportacion);
                    /*if (oNotaDebitoImpuesto.codeOTH != null) */
                    oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxTypeCode", "");
                    if (oNotaDebitoImpuesto.tExportacion != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount", oNotaDebitoImpuesto.tExportacion);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaDebitoImpuesto.Ca02_TaxAmount);
                    if (oNotaDebitoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.idEXP != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.idEXP);
                    if (oNotaDebitoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NDIm_Usuario", oNotaDebitoImpuesto.usuario);
                    if (oNotaDebitoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaDebitoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NDIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NDIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NDIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaDebitoImpuesto.tIcbper > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaDebitoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaDebitoImpuesto.accion);
                    if (oNotaDebitoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaDebitoImpuesto.IdEmisor);
                    if (oNotaDebitoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaDebitoImpuesto.serie);
                    if (oNotaDebitoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaDebitoImpuesto.numero);
                    if (oNotaDebitoImpuesto.tipoICBPER != null) oCommand.Parameters.AddWithValue("@NDIm_Tipo", oNotaDebitoImpuesto.tipoICBPER);
                    if (oNotaDebitoImpuesto.nameICBPER != null) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_Name", oNotaDebitoImpuesto.nameICBPER);
                    /*if (oNotaDebitoImpuesto.codeOTH != null) */
                    oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxTypeCode", "");
                    if (oNotaDebitoImpuesto.tIcbper != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount", oNotaDebitoImpuesto.tIcbper);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaDebitoImpuesto.Ca02_TaxAmount);
                    if (oNotaDebitoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NDIm_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaDebitoImpuesto.idICBPER != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaDebitoImpuesto.idICBPER);
                    if (oNotaDebitoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NDIm_Usuario", oNotaDebitoImpuesto.usuario);
                    if (oNotaDebitoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaDebitoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NDIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NDIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NDIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            return TransaccionCorrecta;
        }
    }
}
