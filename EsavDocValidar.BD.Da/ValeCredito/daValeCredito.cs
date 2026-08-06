using EsavDoc.Validar.BD.Be.ValeCredito;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.ValeCredito
{
    public class daValeCredito
    {
        public bool Guardar(SqlConnection oConnection, beValeCredito oValeCredito)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_ValeCredito_Guardar", oConnection))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oValeCredito.accion);
                oCommand.Parameters.AddWithValue("@VCre_UBLVersionID", oValeCredito.vUbl);
                oCommand.Parameters.AddWithValue("@VCre_CustomizationID", oValeCredito.vCustomID);
                if (oValeCredito.IdSucursal != null) oCommand.Parameters.AddWithValue("@Sucu_IdSucursal", oValeCredito.IdSucursal);
                if (oValeCredito.numero != 0) oCommand.Parameters.AddWithValue("@VCre_Numero", oValeCredito.numero);
                oCommand.Parameters.AddWithValue("@Seri_IdSerie", oValeCredito.serie);
                if (oValeCredito.fechaEmision != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaEmision = DateTime.ParseExact(oValeCredito.fechaEmision + ' ' + oValeCredito.horaEmision, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@VCre_FechaEmision", fechaEmision);
                }
                if (!string.IsNullOrEmpty(oValeCredito.fechaVencimiento) && oValeCredito.fechaVencimiento != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaVencimiento = DateTime.ParseExact(oValeCredito.fechaVencimiento, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@VCre_FechaVencimiento", fechaVencimiento);
                }
                if (oValeCredito.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Ca01_Id", oValeCredito.tipoDocEmision);
                if (oValeCredito.observacion != null) oCommand.Parameters.AddWithValue("@VCre_Observacion", oValeCredito.observacion);
                if (oValeCredito.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Ca02_IdTipoMoneda", oValeCredito.tipoMoneda);
                if (oValeCredito.rucEmisor != null) oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oValeCredito.rucEmisor);
                if (oValeCredito.razonSocial != null) oCommand.Parameters.AddWithValue("@VCre_RazonSocialCliente", oValeCredito.razonSocial);
                if (oValeCredito.docIdentidad != null) oCommand.Parameters.AddWithValue("@Clie_IdCliente", oValeCredito.docIdentidad);
                if (oValeCredito.tipoDocumento != null) oCommand.Parameters.AddWithValue("@Ca06_IdCliente", oValeCredito.tipoDocumento);
                if (oValeCredito.tIgv != 0) oCommand.Parameters.AddWithValue("@VCre_Igv", oValeCredito.tIgv);
                if (oValeCredito.idIGV != null) oCommand.Parameters.AddWithValue("@Ca05_IdIgv", oValeCredito.idIGV);
                if (oValeCredito.tIsc != 0) oCommand.Parameters.AddWithValue("@VCre_Isc", oValeCredito.tIsc);
                if (oValeCredito.idISC != null) oCommand.Parameters.AddWithValue("@Ca05_IdIsc", oValeCredito.idISC);
                if (oValeCredito.tOtrosTributos != 0) oCommand.Parameters.AddWithValue("@VCre_Oth", oValeCredito.tOtrosTributos);
                if (oValeCredito.idOTH != null) oCommand.Parameters.AddWithValue("@Ca05_IdOth", oValeCredito.idOTH);
                if (oValeCredito.tGravada != 0) oCommand.Parameters.AddWithValue("@VCre_Gravado", oValeCredito.tGravada);
                if (oValeCredito.codigotGravada != null) oCommand.Parameters.AddWithValue("@Ca14_IdGravado", oValeCredito.codigotGravada);
                if (oValeCredito.tExonerada != 0) oCommand.Parameters.AddWithValue("@VCre_Exonerado", oValeCredito.tExonerada);
                if (oValeCredito.codigotExonerada != null) oCommand.Parameters.AddWithValue("@Ca14_IdExonerado", oValeCredito.codigotExonerada);
                if (oValeCredito.tInafecta != 0) oCommand.Parameters.AddWithValue("@VCre_Inafecto", oValeCredito.tInafecta);
                if (oValeCredito.codigotInafecta != null) oCommand.Parameters.AddWithValue("@Ca14_IdInafecto", oValeCredito.codigotInafecta);
                if (oValeCredito.tGratuita != 0) oCommand.Parameters.AddWithValue("@VCre_Gratuito", oValeCredito.tGratuita);
                if (oValeCredito.codigotGratuita != null) oCommand.Parameters.AddWithValue("@Ca14_IdGratuito", oValeCredito.codigotGratuita);
                if (oValeCredito.tDescuento != 0) oCommand.Parameters.AddWithValue("@VCre_Descuento", oValeCredito.tDescuento);
                if (oValeCredito.codigotDescuento != null) oCommand.Parameters.AddWithValue("@Ca14_IdDescuento", oValeCredito.codigotDescuento);
                if (oValeCredito.tExportacion != 0) oCommand.Parameters.AddWithValue("@VCre_Exportacion", oValeCredito.tExportacion);
                if (oValeCredito.codigotExportacion != null) oCommand.Parameters.AddWithValue("@Ca14_IdExportacion", oValeCredito.codigotExportacion);
                if (oValeCredito.tBaseImponible != 0) oCommand.Parameters.AddWithValue("@VCre_BaseImponible", oValeCredito.tBaseImponible);
                if (oValeCredito.tImporteTotal != 0) oCommand.Parameters.AddWithValue("@VCre_ImporteTotal", oValeCredito.tImporteTotal);
                if (oValeCredito.email != null) oCommand.Parameters.AddWithValue("@VCre_Correo", oValeCredito.email);
                if (oValeCredito.usuario != null) oCommand.Parameters.AddWithValue("@VCre_Usuario", oValeCredito.usuario);
                if (oValeCredito.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaBase = DateTime.ParseExact(
                        oValeCredito.Fecha,
                        "dd-MM-yyyy",
                        CultureInfo.InvariantCulture
                    );
                    DateTime fechaFinal = fechaBase
                        .AddHours(DateTime.Now.Hour)
                        .AddMinutes(DateTime.Now.Minute)
                        .AddSeconds(DateTime.Now.Second);

                    oCommand.Parameters.AddWithValue("@VCre_Fecha", fechaFinal);
                }
                oCommand.Parameters.AddWithValue("@VCre_Ip", ":1");

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                TransaccionCorrecta = (FilasAfectadas != -1);
            }
            return TransaccionCorrecta;
        }
    }
}
