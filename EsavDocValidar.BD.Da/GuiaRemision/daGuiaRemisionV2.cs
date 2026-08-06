using EsavDoc.Validar.BD.Be.GuiaRemision;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.GuiaRemision
{
    public class daGuiaRemisionV2
    {
        public bool Guardar(SqlConnection oConnection, beGuiaRemisionv2 oGuiaRemision)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemision_Guardar", oConnection))
            {
                DateTime rngMin = (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue;
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (oGuiaRemision.vUbl != null) oCommand.Parameters.AddWithValue("@GRem_UblVersionId", oGuiaRemision.vUbl);
                if (oGuiaRemision.vCustomID != null) oCommand.Parameters.AddWithValue("@GRem_CustomizationId", oGuiaRemision.vCustomID);
                if (oGuiaRemision.IdSucursal != null) oCommand.Parameters.AddWithValue("@Sucu_IdSucursal", oGuiaRemision.IdSucursal);
                if (oGuiaRemision.serie != null) oCommand.Parameters.AddWithValue("@Seri_IdSerie", oGuiaRemision.serie);
                if (oGuiaRemision.numero != 0) oCommand.Parameters.AddWithValue("@GRem_Numero", oGuiaRemision.numero);
                //if (oGuiaRemision.fechaEmision != rngMax.ToString("dd-MM-yyyy HH:mm:ss")) oCommand.Parameters.AddWithValue("@GRem_FechaEmision", oGuiaRemision.fechaEmision);
                if (oGuiaRemision.fechaEmision != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaEmision = DateTime.ParseExact(oGuiaRemision.fechaEmision + ' ' + oGuiaRemision.horaEmision, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@GRem_FechaEmision", fechaEmision);
                }
                if (oGuiaRemision.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Ca01_Id", oGuiaRemision.tipoDocEmision);
                if (oGuiaRemision.observaciones != null) oCommand.Parameters.AddWithValue("@GRem_Observacion", oGuiaRemision.observaciones);
                if (oGuiaRemision.serieBaja != null) oCommand.Parameters.AddWithValue("@Seri_IdSerieBaja", oGuiaRemision.serieBaja);
                if (oGuiaRemision.numeroBaja != "") oCommand.Parameters.AddWithValue("@GRem_NumeroBaja", oGuiaRemision.numeroBaja);
                if (oGuiaRemision.codigoTipoDocElectBaja != null) oCommand.Parameters.AddWithValue("@Ca01_IdBaja", oGuiaRemision.codigoTipoDocElectBaja);
                if (oGuiaRemision.rucEmisor != null) oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oGuiaRemision.rucEmisor);
                if (oGuiaRemision.razonsocialEmisor != null) oCommand.Parameters.AddWithValue("@GRem_RazonSocialEmisor", oGuiaRemision.razonsocialEmisor);
                if (oGuiaRemision.tipoDocEmisor != null) oCommand.Parameters.AddWithValue("@Ca06_IdEmisor", oGuiaRemision.tipoDocEmisor);
                if (oGuiaRemision.nroDocumentoDestinatario != null) oCommand.Parameters.AddWithValue("@Clie_IdCliente", oGuiaRemision.nroDocumentoDestinatario);
                if (oGuiaRemision.tipoDocumentoDestinatario != null) oCommand.Parameters.AddWithValue("@Ca06_IdCliente", oGuiaRemision.tipoDocumentoDestinatario);
                if (oGuiaRemision.razonSocialDestinatario != null) oCommand.Parameters.AddWithValue("@GRem_NombresCliente", oGuiaRemision.razonSocialDestinatario);
                if (oGuiaRemision.nroDocumentoProveedor != null) oCommand.Parameters.AddWithValue("@Prov_IdProveedor", oGuiaRemision.nroDocumentoProveedor);
                if (oGuiaRemision.tipoDocumentoProveedor != null) oCommand.Parameters.AddWithValue("@Ca06_IdProveedor", oGuiaRemision.tipoDocumentoProveedor);
                if (oGuiaRemision.razonSocialProveedor != null) oCommand.Parameters.AddWithValue("@GRem_RazonSocialProveedor", oGuiaRemision.razonSocialProveedor);
                if (oGuiaRemision.idmotivoTraslado != null) oCommand.Parameters.AddWithValue("@Ca20_IdMotivoTraslado", oGuiaRemision.idmotivoTraslado);
                if (oGuiaRemision.motivoTrasladoText != null) oCommand.Parameters.AddWithValue("@GRem_MotivoTraslado", oGuiaRemision.motivoTrasladoText);
                oCommand.Parameters.AddWithValue("@GRem_TransbordoProgramado", string.IsNullOrWhiteSpace(oGuiaRemision.esTransbordoProgramado) ? false : true);
                if (oGuiaRemision.pesoBruto != 0) oCommand.Parameters.AddWithValue("@GRem_PesoBruto", oGuiaRemision.pesoBruto);
                if (oGuiaRemision.unidadPesoBruto != null) oCommand.Parameters.AddWithValue("@Ca03_IdPesoBruto", oGuiaRemision.unidadPesoBruto);
                if (oGuiaRemision.numeroBultos != 0) oCommand.Parameters.AddWithValue("@GRem_NroBulto", oGuiaRemision.numeroBultos);
                if (oGuiaRemision.modalidadTraslado != null) oCommand.Parameters.AddWithValue("@Ca18_IdModalidadTraslado", oGuiaRemision.modalidadTraslado);
                if (oGuiaRemision.fechaInicioTrasladoPrivado != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaInicioTrasladoPrivado = DateTime.ParseExact(oGuiaRemision.fechaInicioTrasladoPrivado, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@GRem_FechaInicioTraslado", fechaInicioTrasladoPrivado);
                }
                if (oGuiaRemision.fechaEntregaBienesEmpresaTransporte != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaEntregaBienesEmpresaTransporte = DateTime.ParseExact(oGuiaRemision.fechaEntregaBienesEmpresaTransporte, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@GRem_FechaEntregaBienes", fechaEntregaBienesEmpresaTransporte);
                }
                if (oGuiaRemision.nroDocumentoEmpresaTransporte != null) oCommand.Parameters.AddWithValue("@Tran_IdTransportista", oGuiaRemision.nroDocumentoEmpresaTransporte);
                if (oGuiaRemision.razonSocialEmpresaTransporte != null) oCommand.Parameters.AddWithValue("@GRem_RazonSocialTransportista", oGuiaRemision.razonSocialEmpresaTransporte);
                if (oGuiaRemision.tipoDocumentoEmpresaTransporte != null) oCommand.Parameters.AddWithValue("@Ca06_IdTransportista", oGuiaRemision.tipoDocumentoEmpresaTransporte);
                if (oGuiaRemision.codigoPuntoPartida != null) oCommand.Parameters.AddWithValue("@GRem_CodigoEstablecimientoPartida", oGuiaRemision.codigoPuntoPartida);
                if (oGuiaRemision.direccionPuntoPartida != null) oCommand.Parameters.AddWithValue("@GRem_DireccionPuntoPartida", oGuiaRemision.direccionPuntoPartida);
                if (oGuiaRemision.codigoPuntoLlegada != null) oCommand.Parameters.AddWithValue("@GRem_CodigoEstablecimientoLlegada", oGuiaRemision.codigoPuntoLlegada);
                if (oGuiaRemision.direccionPuntoLlegada != null) oCommand.Parameters.AddWithValue("@GRem_DireccionPuntoLlegada", oGuiaRemision.direccionPuntoLlegada);
                if (oGuiaRemision.codPuertoEmbarque != null) oCommand.Parameters.AddWithValue("@GRem_CodigoPuerto", oGuiaRemision.codPuertoEmbarque);
                if (oGuiaRemision.ubigeoPuntoPartida != null) oCommand.Parameters.AddWithValue("@Ca04_IdPuntoPartida", oGuiaRemision.ubigeoPuntoPartida);
                if (oGuiaRemision.ubigeoPuntoLlegada != null) oCommand.Parameters.AddWithValue("@Ca04_IdPuntoLlegada", oGuiaRemision.ubigeoPuntoLlegada);
                if (oGuiaRemision.email != null) oCommand.Parameters.AddWithValue("@GRem_Correo", oGuiaRemision.email);
                if (!string.IsNullOrEmpty(oGuiaRemision.esTransladoM1L)) oCommand.Parameters.AddWithValue("@GRem_IndicadorTrasladoVehiculosM1oL", "1");
                if (!string.IsNullOrEmpty(oGuiaRemision.esTrasladoTotalDAM)) oCommand.Parameters.AddWithValue("@GRem_IndicadorTrasladoTotalDAMoDS", "1");
                oCommand.Parameters.AddWithValue("@GRem_Usuario", oGuiaRemision.usuario);
                if (oGuiaRemision.Fecha != rngMax.ToString("dd-MM-yyyy HH:mm:ss"))
                {
                    DateTime fechaCreacion = DateTime.ParseExact(oGuiaRemision.Fecha, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@GRem_Fecha", fechaCreacion);
                }

                oCommand.Parameters.AddWithValue("@GRem_Ip", oGuiaRemision.Ip);
                oCommand.Parameters.AddWithValue("@GRem_Registro", 1);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
    }
}
