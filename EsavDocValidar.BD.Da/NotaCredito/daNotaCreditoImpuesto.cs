using EsavDoc.Validar.BD.Be.NotaCredito;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.NotaCredito
{
    public class daNotaCreditoImpuesto
    {
        public bool Guardar(SqlConnection oConnection, beNotaCreditoImpuesto oNotaCreditoImpuesto)
        {
            bool TransaccionCorrecta = true;
            DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;
            if (oNotaCreditoImpuesto.nameIGV == "IGV" && oNotaCreditoImpuesto.tExonerada == 0 && oNotaCreditoImpuesto.tExportacion == 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoImpuesto.accion);
                    if (oNotaCreditoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoImpuesto.IdEmisor);
                    if (oNotaCreditoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoImpuesto.serie);
                    if (oNotaCreditoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoImpuesto.numero);
                    if (oNotaCreditoImpuesto.tipoIGV != null) oCommand.Parameters.AddWithValue("@NCIm_Tipo", oNotaCreditoImpuesto.tipoIGV);
                    if (oNotaCreditoImpuesto.nameIGV != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_Name", oNotaCreditoImpuesto.nameIGV);
                    if (oNotaCreditoImpuesto.codeIGV != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxTypeCode", oNotaCreditoImpuesto.codeIGV);
                    if (oNotaCreditoImpuesto.tIgv != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount", oNotaCreditoImpuesto.tIgv);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaCreditoImpuesto.Ca02_TaxAmount);
                    if (oNotaCreditoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.idIGV != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.idIGV);
                    if (oNotaCreditoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NCIm_Usuario", oNotaCreditoImpuesto.usuario);
                    //if (oNotaCreditoImpuesto.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCIm_Fecha", oNotaCreditoImpuesto.Fecha);
                    if (oNotaCreditoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaCreditoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NCIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NCIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NCIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaCreditoImpuesto.nameGravada == "GRAVADO" && oNotaCreditoImpuesto.tGravada > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoImpuesto.accion);
                    if (oNotaCreditoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoImpuesto.IdEmisor);
                    if (oNotaCreditoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoImpuesto.serie);
                    if (oNotaCreditoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoImpuesto.numero);
                    if (oNotaCreditoImpuesto.tipoGravada != null) oCommand.Parameters.AddWithValue("@NCIm_Tipo", oNotaCreditoImpuesto.tipoGravada);
                    if (oNotaCreditoImpuesto.nameGravada != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_Name", oNotaCreditoImpuesto.nameGravada);
                    /*if (oNotaCreditoImpuesto.codigotGravada != null)*/
                    oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxTypeCode", "");
                    if (oNotaCreditoImpuesto.tGravada != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount", oNotaCreditoImpuesto.tGravada);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaCreditoImpuesto.Ca02_TaxAmount);
                    if (oNotaCreditoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.codigotGravada != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.codigotGravada);
                    if (oNotaCreditoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NCIm_Usuario", oNotaCreditoImpuesto.usuario);
                    //if (oNotaCreditoImpuesto.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCIm_Fecha", oNotaCreditoImpuesto.Fecha);
                    if (oNotaCreditoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaCreditoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NCIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NCIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NCIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaCreditoImpuesto.tInafecta > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoImpuesto.accion);
                    if (oNotaCreditoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoImpuesto.IdEmisor);
                    if (oNotaCreditoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoImpuesto.serie);
                    if (oNotaCreditoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoImpuesto.numero);
                    if (oNotaCreditoImpuesto.tipoInafecta != null) oCommand.Parameters.AddWithValue("@NCIm_Tipo", oNotaCreditoImpuesto.tipoInafecta);
                    if (oNotaCreditoImpuesto.nameInafecta != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_Name", oNotaCreditoImpuesto.nameInafecta);
                    /*if (oNotaCreditoImpuesto.codigotGravada != null)*/
                    oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxTypeCode", "");
                    if (oNotaCreditoImpuesto.tInafecta != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount", oNotaCreditoImpuesto.tInafecta);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaCreditoImpuesto.Ca02_TaxAmount);
                    //if (oNotaCreditoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.tInafecta != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.tInafecta);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.codigotInafecta != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.codigotInafecta);
                    if (oNotaCreditoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NCIm_Usuario", oNotaCreditoImpuesto.usuario);
                    //if (oNotaCreditoImpuesto.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCIm_Fecha", oNotaCreditoImpuesto.Fecha);
                    if (oNotaCreditoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaCreditoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NCIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NCIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NCIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaCreditoImpuesto.tGratuita > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoImpuesto.accion);
                    if (oNotaCreditoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoImpuesto.IdEmisor);
                    if (oNotaCreditoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoImpuesto.serie);
                    if (oNotaCreditoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoImpuesto.numero);
                    if (oNotaCreditoImpuesto.tipoGratuita != null) oCommand.Parameters.AddWithValue("@NCIm_Tipo", oNotaCreditoImpuesto.tipoGratuita);
                    if (oNotaCreditoImpuesto.nameGratuita != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_Name", oNotaCreditoImpuesto.nameGratuita);
                    /*if (oNotaCreditoImpuesto.codigotGratuita != null)*/
                    oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxTypeCode", "");
                    if (oNotaCreditoImpuesto.tGratuita != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount", oNotaCreditoImpuesto.tGratuita);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaCreditoImpuesto.Ca02_TaxAmount);
                    if (oNotaCreditoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.codigotGratuita != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.codigotGratuita);
                    if (oNotaCreditoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NCIm_Usuario", oNotaCreditoImpuesto.usuario);
                    //if (oNotaCreditoImpuesto.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCIm_Fecha", oNotaCreditoImpuesto.Fecha);
                    if (oNotaCreditoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaCreditoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NCIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NCIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NCIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaCreditoImpuesto.tExonerada > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoImpuesto.accion);
                    if (oNotaCreditoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoImpuesto.IdEmisor);
                    if (oNotaCreditoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoImpuesto.serie);
                    if (oNotaCreditoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoImpuesto.numero);
                    if (oNotaCreditoImpuesto.tipoExonerada != null) oCommand.Parameters.AddWithValue("@NCIm_Tipo", oNotaCreditoImpuesto.tipoExonerada);
                    if (oNotaCreditoImpuesto.nameExonerada != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_Name", oNotaCreditoImpuesto.nameExonerada);
                    if (oNotaCreditoImpuesto.codeEXO != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxTypeCode", oNotaCreditoImpuesto.codeEXO);
                    if (oNotaCreditoImpuesto.tExonerada != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount", oNotaCreditoImpuesto.tExonerada);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaCreditoImpuesto.Ca02_TaxAmount);
                    if (oNotaCreditoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.codigotExonerada != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.codigotExonerada);
                    if (oNotaCreditoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NCIm_Usuario", oNotaCreditoImpuesto.usuario);
                    //if (oNotaCreditoImpuesto.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCIm_Fecha", oNotaCreditoImpuesto.Fecha);
                    if (oNotaCreditoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaCreditoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NCIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NCIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NCIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaCreditoImpuesto.tIsc > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoImpuesto.accion);
                    if (oNotaCreditoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoImpuesto.IdEmisor);
                    if (oNotaCreditoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoImpuesto.serie);
                    if (oNotaCreditoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoImpuesto.numero);
                    if (oNotaCreditoImpuesto.tipoISC != null) oCommand.Parameters.AddWithValue("@NCIm_Tipo", oNotaCreditoImpuesto.tipoISC);
                    if (oNotaCreditoImpuesto.nameISC != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_Name", oNotaCreditoImpuesto.nameISC);
                    if (oNotaCreditoImpuesto.codeISC != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxTypeCode", oNotaCreditoImpuesto.codeISC);
                    if (oNotaCreditoImpuesto.tIsc != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount", oNotaCreditoImpuesto.tIsc);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaCreditoImpuesto.Ca02_TaxAmount);
                    if (oNotaCreditoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.idISC != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.idISC);
                    if (oNotaCreditoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NCIm_Usuario", oNotaCreditoImpuesto.usuario);
                    //if (oNotaCreditoImpuesto.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCIm_Fecha", oNotaCreditoImpuesto.Fecha);
                    if (oNotaCreditoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaCreditoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NCIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NCIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NCIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaCreditoImpuesto.tOtrosTributos > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoImpuesto.accion);
                    if (oNotaCreditoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoImpuesto.IdEmisor);
                    if (oNotaCreditoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoImpuesto.serie);
                    if (oNotaCreditoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoImpuesto.numero);
                    if (oNotaCreditoImpuesto.tipoOTH != null) oCommand.Parameters.AddWithValue("@NCIm_Tipo", oNotaCreditoImpuesto.tipoOTH);
                    if (oNotaCreditoImpuesto.nameOTH != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_Name", oNotaCreditoImpuesto.nameOTH);
                    if (oNotaCreditoImpuesto.codeOTH != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxTypeCode", oNotaCreditoImpuesto.codeOTH);
                    if (oNotaCreditoImpuesto.tOtrosTributos != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount", oNotaCreditoImpuesto.tOtrosTributos);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaCreditoImpuesto.Ca02_TaxAmount);
                    if (oNotaCreditoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.idOTH != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.idOTH);
                    if (oNotaCreditoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NCIm_Usuario", oNotaCreditoImpuesto.usuario);
                    //if (oNotaCreditoImpuesto.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCIm_Fecha", oNotaCreditoImpuesto.Fecha);
                    if (oNotaCreditoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaCreditoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NCIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NCIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NCIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaCreditoImpuesto.tExportacion > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoImpuesto_Guardar", oConnection))
                {
                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoImpuesto.accion);
                    if (oNotaCreditoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoImpuesto.IdEmisor);
                    if (oNotaCreditoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoImpuesto.serie);
                    if (oNotaCreditoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoImpuesto.numero);
                    if (oNotaCreditoImpuesto.tipoExportacion != null) oCommand.Parameters.AddWithValue("@NCIm_Tipo", oNotaCreditoImpuesto.tipoExportacion);
                    if (oNotaCreditoImpuesto.nameExportacion != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_Name", oNotaCreditoImpuesto.nameExportacion);
                    /*if (oNotaCreditoImpuesto.codeOTH != null) */
                    oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxTypeCode", "FRE");
                    if (oNotaCreditoImpuesto.tExportacion != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount", oNotaCreditoImpuesto.tExportacion);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaCreditoImpuesto.Ca02_TaxAmount);
                    if (oNotaCreditoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.idEXP != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.idEXP);
                    if (oNotaCreditoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NCIm_Usuario", oNotaCreditoImpuesto.usuario);
                    //if (oNotaCreditoImpuesto.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCIm_Fecha", oNotaCreditoImpuesto.Fecha);
                    if (oNotaCreditoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaCreditoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NCIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NCIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NCIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();

                    TransaccionCorrecta = (FilasAfectadas != -1);
                }
            }
            if (oNotaCreditoImpuesto.tIcbper > 0)
            {
                using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_NotaCreditoImpuesto_Guardar", oConnection))
                {
                    /*INSERTAMOS GRAVADO*/

                    oCommand.CommandType = CommandType.StoredProcedure;
                    oCommand.Parameters.AddWithValue("@Accion", oNotaCreditoImpuesto.accion);
                    if (oNotaCreditoImpuesto.IdEmisor != null) oCommand.Parameters.AddWithValue("@IdEmisor", oNotaCreditoImpuesto.IdEmisor);
                    if (oNotaCreditoImpuesto.serie != null) oCommand.Parameters.AddWithValue("@Serie", oNotaCreditoImpuesto.serie);
                    if (oNotaCreditoImpuesto.numero != null) oCommand.Parameters.AddWithValue("@Numero", oNotaCreditoImpuesto.numero);
                    if (oNotaCreditoImpuesto.tipoICBPER != null) oCommand.Parameters.AddWithValue("@NCIm_Tipo", oNotaCreditoImpuesto.tipoICBPER);
                    if (oNotaCreditoImpuesto.nameICBPER != null) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_Name", oNotaCreditoImpuesto.nameICBPER);
                    /*if (oNotaCreditoImpuesto.codeOTH != null) */
                    oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxTypeCode", "");
                    if (oNotaCreditoImpuesto.tIcbper != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount", oNotaCreditoImpuesto.tIcbper);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount", oNotaCreditoImpuesto.Ca02_TaxAmount);
                    if (oNotaCreditoImpuesto.TaxAmount_TaxSubTotal != 0) oCommand.Parameters.AddWithValue("@NCIm_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal != null) oCommand.Parameters.AddWithValue("@Ca02_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.Ca02_TaxAmount_TaxSubTotal);
                    if (oNotaCreditoImpuesto.idICBPER != null) oCommand.Parameters.AddWithValue("@Ca05_TaxAmount_TaxSubTotal", oNotaCreditoImpuesto.idICBPER);
                    if (oNotaCreditoImpuesto.usuario != null) oCommand.Parameters.AddWithValue("@NCIm_Usuario", oNotaCreditoImpuesto.usuario);
                    //if (oNotaCreditoImpuesto.Fecha != DateTime.MinValue) oCommand.Parameters.AddWithValue("@NCIm_Fecha", oNotaCreditoImpuesto.Fecha);
                    if (oNotaCreditoImpuesto.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                    {
                        DateTime fecha = DateTime.ParseExact(oNotaCreditoImpuesto.Fecha, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                        oCommand.Parameters.AddWithValue("@NCIm_Fecha", fecha);
                    }
                    oCommand.Parameters.AddWithValue("@NCIm_Ip", "");
                    oCommand.Parameters.AddWithValue("@NCIm_Estado", true);

                    int FilasAfectadas = oCommand.ExecuteNonQuery();
                    if (FilasAfectadas == -1) TransaccionCorrecta = false;
                }

            }
            return TransaccionCorrecta;
        }
    }
}
