using EsavDoc.Validar.BD.Be.ResumenDiario;
using System.Data;
using System.Data.SqlClient;

namespace EsavDocValidar.BD.Da.ResumenDiario
{
    public class daResumenDiarioDetalle
    {
        public bool Guardar(SqlConnection oConnection, beResumenDiarioDetalle oResumenDiarioDetalle)
        {
            bool TransaccionCorrecta = true;
            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_ResumenDiarioDetalle_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oResumenDiarioDetalle.Accion);
                if (oResumenDiarioDetalle.rucEmisor != null) oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oResumenDiarioDetalle.rucEmisor);
                if (oResumenDiarioDetalle.IdSerie != null) oCommand.Parameters.AddWithValue("@RDia_IdSerie", oResumenDiarioDetalle.IdSerie);
                if (oResumenDiarioDetalle.NumeroResumen != 0) oCommand.Parameters.AddWithValue("@RDia_Numero", oResumenDiarioDetalle.NumeroResumen);
                if (oResumenDiarioDetalle.NroItem != 0) oCommand.Parameters.AddWithValue("@RDDe_NroItem", oResumenDiarioDetalle.NroItem);
                if (oResumenDiarioDetalle.codigoTipoDocElec != null) oCommand.Parameters.AddWithValue("@Ca01_IdTipoDocumentoEmision", oResumenDiarioDetalle.codigoTipoDocElec);
                if (oResumenDiarioDetalle.serie != null) oCommand.Parameters.AddWithValue("@Seri_IdSerie", oResumenDiarioDetalle.serie);
                if (oResumenDiarioDetalle.numero != 0) oCommand.Parameters.AddWithValue("@RDDe_Numero", oResumenDiarioDetalle.numero);
                if (oResumenDiarioDetalle.codigoTipoDocElecReferencia != null) oCommand.Parameters.AddWithValue("@Ca01_IdTipoDocumentoEmisionReferencia", oResumenDiarioDetalle.codigoTipoDocElecReferencia);
                if (oResumenDiarioDetalle.serieReferencia != null) oCommand.Parameters.AddWithValue("@RDDe_IdSerieReferencia", oResumenDiarioDetalle.serieReferencia);
                if (oResumenDiarioDetalle.numeroReferencia != 0) oCommand.Parameters.AddWithValue("@RDDe_NumeroReferencia", oResumenDiarioDetalle.numeroReferencia);
                if (oResumenDiarioDetalle.tipoDocCliente != null) oCommand.Parameters.AddWithValue("@Ca06_IdCliente", oResumenDiarioDetalle.tipoDocCliente);
                if (oResumenDiarioDetalle.nroDocCliente != null) oCommand.Parameters.AddWithValue("@Clie_IdCliente", oResumenDiarioDetalle.nroDocCliente);
                if (oResumenDiarioDetalle.Moneda != null) oCommand.Parameters.AddWithValue("@Ca02_IdTipoMoneda", oResumenDiarioDetalle.Moneda);
                if (oResumenDiarioDetalle.idGravado != null) oCommand.Parameters.AddWithValue("@Ca11_IdImporteGravado", oResumenDiarioDetalle.idGravado);
                if (oResumenDiarioDetalle.gravado != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteGravado", oResumenDiarioDetalle.gravado);
                if (oResumenDiarioDetalle.idExonerado != null) oCommand.Parameters.AddWithValue("@Ca11_IdImporteExonerado", oResumenDiarioDetalle.idExonerado);
                if (oResumenDiarioDetalle.exonerado != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteExonerado", oResumenDiarioDetalle.exonerado);
                if (oResumenDiarioDetalle.idInafecto != null) oCommand.Parameters.AddWithValue("@Ca11_IdImporteInafecto", oResumenDiarioDetalle.idInafecto);
                if (oResumenDiarioDetalle.inafecto != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteInafecto", oResumenDiarioDetalle.inafecto);
                if (oResumenDiarioDetalle.idGratuito != null) oCommand.Parameters.AddWithValue("@Ca11_IdImporteGratuito", oResumenDiarioDetalle.idGratuito);
                if (oResumenDiarioDetalle.gratuito != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteGratuito", oResumenDiarioDetalle.gratuito);
                if (oResumenDiarioDetalle.idExportacion != null) oCommand.Parameters.AddWithValue("@Ca11_IdImporteExportacion", oResumenDiarioDetalle.idExportacion);
                if (oResumenDiarioDetalle.exportacion != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteExportacion", oResumenDiarioDetalle.exportacion);
                oCommand.Parameters.AddWithValue("@RDDe_IndicadorDescuento", oResumenDiarioDetalle.indicadorDescuento);
                if (oResumenDiarioDetalle.descuento != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteDescuento", oResumenDiarioDetalle.descuento);
                oCommand.Parameters.AddWithValue("@RDDe_IndicadorOtroCargo", oResumenDiarioDetalle.indicadorOtrosCargos);
                if (oResumenDiarioDetalle.otrosCargos != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteOtroCargo", oResumenDiarioDetalle.otrosCargos);
                if (oResumenDiarioDetalle.idIgv != null) oCommand.Parameters.AddWithValue("@Ca05_IdImporteIgv", oResumenDiarioDetalle.idIgv);
                if (oResumenDiarioDetalle.igv != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteIgv", oResumenDiarioDetalle.igv);
                if (oResumenDiarioDetalle.idIsc != null) oCommand.Parameters.AddWithValue("@Ca05_IdImporteIsc", oResumenDiarioDetalle.idIsc);
                if (oResumenDiarioDetalle.isc != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteIsc", oResumenDiarioDetalle.isc);
                if (oResumenDiarioDetalle.idOth != null) oCommand.Parameters.AddWithValue("@Ca05_IdImporteOth", oResumenDiarioDetalle.idOth);
                if (oResumenDiarioDetalle.oth != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteOth", oResumenDiarioDetalle.oth);
                if (oResumenDiarioDetalle.regimen != null) oCommand.Parameters.AddWithValue("@RDDe_RegimenPercepcion", oResumenDiarioDetalle.regimen);
                if (oResumenDiarioDetalle.baseImponible != 0) oCommand.Parameters.AddWithValue("@RDDe_BaseImponiblePercepcion", oResumenDiarioDetalle.baseImponible);
                if (oResumenDiarioDetalle.importePercepcion != 0) oCommand.Parameters.AddWithValue("@RDDe_ImportePercepcion", oResumenDiarioDetalle.importePercepcion);
                if (oResumenDiarioDetalle.importeCobrar != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteTotalCobrar", oResumenDiarioDetalle.importeCobrar);
                if (oResumenDiarioDetalle.importeTotal != 0) oCommand.Parameters.AddWithValue("@RDDe_ImporteTotal", oResumenDiarioDetalle.importeTotal);
                if (oResumenDiarioDetalle.estado != 0) oCommand.Parameters.AddWithValue("@RDDe_Estado", oResumenDiarioDetalle.estado);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                TransaccionCorrecta = FilasAfectadas > 0;
            }
            return TransaccionCorrecta;
        }
    }
}
