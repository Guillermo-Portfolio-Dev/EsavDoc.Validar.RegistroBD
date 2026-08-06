using EsavDoc.Validar.BD.Be.DocumentoCobranza;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.DocumentoCobranza
{
    public class daDocumentoCobranza
    {
        public bool Guardar(SqlConnection oConnection, beDocumentoCobranza oDocumentoCobranza, DocumentoCobranzaTotal eTotal)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_DocumentoCobranza_Guardar", oConnection))
            {
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oDocumentoCobranza.accion);
                oCommand.Parameters.AddWithValue("@DCob_UBLVersionID", oDocumentoCobranza.vUbl);
                oCommand.Parameters.AddWithValue("@DCob_CustomizationID", oDocumentoCobranza.vCustomID);
                if (oDocumentoCobranza.numero != 0) oCommand.Parameters.AddWithValue("@DCob_Numero", oDocumentoCobranza.numero);
                if (oDocumentoCobranza.IdSucursal != null) oCommand.Parameters.AddWithValue("@Sucu_IdSucursal", oDocumentoCobranza.IdSucursal);
                oCommand.Parameters.AddWithValue("@Seri_IdSerie", oDocumentoCobranza.serie);
                if (oDocumentoCobranza.fechaEmision != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaEmision = DateTime.ParseExact(oDocumentoCobranza.fechaEmision + ' ' + oDocumentoCobranza.horaEmision, "dd-MM-yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@DCob_FechaEmision", fechaEmision);
                }
                if (!string.IsNullOrEmpty(oDocumentoCobranza.fechaVencimiento) && oDocumentoCobranza.fechaVencimiento != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaVencimiento = DateTime.ParseExact(oDocumentoCobranza.fechaVencimiento, "dd-MM-yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@DCob_FechaVencimiento", fechaVencimiento);
                }
                if (oDocumentoCobranza.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Ca01_Id", oDocumentoCobranza.tipoDocEmision);
                if (oDocumentoCobranza.observacion != null) oCommand.Parameters.AddWithValue("@DCob_Observacion", oDocumentoCobranza.observacion);
                if (oDocumentoCobranza.tipoMoneda != null) oCommand.Parameters.AddWithValue("@Ca02_IdTipoMoneda", oDocumentoCobranza.tipoMoneda);
                if (oDocumentoCobranza.rucEmisor != null) oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oDocumentoCobranza.rucEmisor);
                if (oDocumentoCobranza.razonSocial != null) oCommand.Parameters.AddWithValue("@DCob_RazonSocialCliente", oDocumentoCobranza.razonSocial);
                if (oDocumentoCobranza.docIdentidad != null) oCommand.Parameters.AddWithValue("@Clie_IdCliente", oDocumentoCobranza.docIdentidad);
                if (oDocumentoCobranza.tipoDocumento != null) oCommand.Parameters.AddWithValue("@Ca06_IdCliente", oDocumentoCobranza.tipoDocumento);
                if (oDocumentoCobranza.direccion != null) oCommand.Parameters.AddWithValue("@DCob_AccountingCustomerParty_Party_PostalAddress_StreetName", oDocumentoCobranza.direccion);
                if (eTotal.tIgv != 0) oCommand.Parameters.AddWithValue("@DCob_Igv", eTotal.tIgv);
                if (eTotal.idIGV != null) oCommand.Parameters.AddWithValue("@Ca05_IdIgv", eTotal.idIGV);
                if (eTotal.tIsc != 0) oCommand.Parameters.AddWithValue("@DCob_Isc", eTotal.tIsc);
                if (eTotal.idISC != null) oCommand.Parameters.AddWithValue("@Ca05_IdIsc", eTotal.idISC);
                if (eTotal.tOtrosTributos != 0) oCommand.Parameters.AddWithValue("@DCob_Oth", eTotal.tOtrosTributos);
                if (eTotal.idOTH != null) oCommand.Parameters.AddWithValue("@Ca05_IdOth", eTotal.idOTH);
                if (eTotal.tOtrosCargos != 0) oCommand.Parameters.AddWithValue("@DCob_OtroCargo", eTotal.tOtrosCargos);
                if (eTotal.tGravada != 0) oCommand.Parameters.AddWithValue("@DCob_Gravado", eTotal.tGravada);
                if (eTotal.codigotGravada != null) oCommand.Parameters.AddWithValue("@Ca14_IdGravado", eTotal.codigotGravada);
                if (eTotal.tExonerada != 0) oCommand.Parameters.AddWithValue("@DCob_Exonerado", eTotal.tExonerada);
                if (eTotal.codigotExonerada != null) oCommand.Parameters.AddWithValue("@Ca14_IdExonerado", eTotal.codigotExonerada);
                if (eTotal.tInafecta != 0) oCommand.Parameters.AddWithValue("@DCob_Inafecto", eTotal.tInafecta);
                if (eTotal.codigotInafecta != null) oCommand.Parameters.AddWithValue("@Ca14_IdInafecto", eTotal.codigotInafecta);
                if (eTotal.tGratuita != 0) oCommand.Parameters.AddWithValue("@DCob_Gratuito", eTotal.tGratuita);
                if (eTotal.codigotGratuita != null) oCommand.Parameters.AddWithValue("@Ca14_IdGratuito", eTotal.codigotGratuita);
                if (eTotal.tDescuento != 0) oCommand.Parameters.AddWithValue("@DCob_Descuento", eTotal.tDescuento);
                if (eTotal.codigotDescuento != null) oCommand.Parameters.AddWithValue("@Ca14_IdDescuento", eTotal.codigotDescuento);
                if (eTotal.tExportacion != 0) oCommand.Parameters.AddWithValue("@DCob_Exportacion", eTotal.tExportacion);
                if (eTotal.codigotExportacion != null) oCommand.Parameters.AddWithValue("@Ca14_IdExportacion", eTotal.codigotExportacion);
                if (eTotal.tBaseImponible != 0) oCommand.Parameters.AddWithValue("@DCob_BaseImponible", eTotal.tBaseImponible);
                if (eTotal.tImporteTotal != 0) oCommand.Parameters.AddWithValue("@DCob_ImporteTotal", eTotal.tImporteTotal);
                //if (eTotal.tImporteCobrar != 0) oCommand.Parameters.AddWithValue("@Dcob_ImporteaCobrar", eTotal.tImporteCobrar);
                if (oDocumentoCobranza.email != null) oCommand.Parameters.AddWithValue("@DCob_Correo", oDocumentoCobranza.email);
                if (oDocumentoCobranza.usuario != null) oCommand.Parameters.AddWithValue("@DCob_Usuario", oDocumentoCobranza.usuario);
                if (oDocumentoCobranza.Fecha != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaBase = DateTime.ParseExact(
                        oDocumentoCobranza.Fecha,
                        "dd-MM-yyyy",
                        CultureInfo.InvariantCulture
                    );
                    DateTime fechaFinal = fechaBase
                        .AddHours(DateTime.Now.Hour)
                        .AddMinutes(DateTime.Now.Minute)
                        .AddSeconds(DateTime.Now.Second);

                    oCommand.Parameters.AddWithValue("@DCob_Fecha", fechaFinal);
                }
                if (oDocumentoCobranza.Ip != null) oCommand.Parameters.AddWithValue("@DCob_Ip", oDocumentoCobranza.Ip);

                int FilasAfectadas = oCommand.ExecuteNonQuery();
                TransaccionCorrecta = (FilasAfectadas != -1);
            }
            return TransaccionCorrecta;
        }
    }
}
