using EsavDoc.Validar.BD.Be.GuiaRemisionTransportista;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;

namespace EsavDocValidar.BD.Da.GuiaRemisionTransportista
{
    public class daGuiaTransportistaV2
    {
        public bool Guardar(SqlConnection oConnection, beGuiaTransportista oGuiaRemision)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionTransportista_Guardar", oConnection))
            {
                DateTime rngMin = (DateTime)System.Data.SqlTypes.SqlDateTime.MinValue;
                DateTime rngMax = (DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue;

                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", oGuiaRemision.accion);
                if (oGuiaRemision.vUbl != null) oCommand.Parameters.AddWithValue("@GRTr_UblVersionId", oGuiaRemision.vUbl);
                if (oGuiaRemision.vCustomID != null) oCommand.Parameters.AddWithValue("@GRTr_CustomizationId", oGuiaRemision.vCustomID);
                if (oGuiaRemision.IdSucursal != null) oCommand.Parameters.AddWithValue("@Sucu_IdSucursal", oGuiaRemision.IdSucursal);
                if (oGuiaRemision.serie != null) oCommand.Parameters.AddWithValue("@Seri_IdSerie", oGuiaRemision.serie);
                if (oGuiaRemision.numero != 0) oCommand.Parameters.AddWithValue("@GRTr_Numero", oGuiaRemision.numero);
                if (oGuiaRemision.fechaEmision != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaEmision = DateTime.ParseExact(oGuiaRemision.fechaEmision + ' ' + oGuiaRemision.horaEmision, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@GRTr_FechaEmision", fechaEmision);
                }
                if (oGuiaRemision.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Ca01_Id", oGuiaRemision.tipoDocEmision);
                if (oGuiaRemision.observaciones != null) oCommand.Parameters.AddWithValue("@GRTr_Observacion", oGuiaRemision.observaciones);
                if (oGuiaRemision.serieBaja != null) oCommand.Parameters.AddWithValue("@Seri_IdSerieBaja", oGuiaRemision.serieBaja);
                if (oGuiaRemision.numeroBaja != "") oCommand.Parameters.AddWithValue("@GRTr_NumeroBaja", oGuiaRemision.numeroBaja);
                if (oGuiaRemision.codigoTipoDocElectBaja != null) oCommand.Parameters.AddWithValue("@Ca01_IdBaja", oGuiaRemision.codigoTipoDocElectBaja);
                if (oGuiaRemision.rucEmisor != null) oCommand.Parameters.AddWithValue("@Emis_IdEmisor", oGuiaRemision.rucEmisor);
                if (oGuiaRemision.razonsocialEmisor != null) oCommand.Parameters.AddWithValue("@GRTr_RazonSocialEmisor", oGuiaRemision.razonsocialEmisor);
                if (oGuiaRemision.tipoDocEmision != null) oCommand.Parameters.AddWithValue("@Ca06_IdEmisor", oGuiaRemision.tipoDocEmision);
                if (oGuiaRemision.nroDocumentoDestinatario != null) oCommand.Parameters.AddWithValue("@Clie_IdCliente", oGuiaRemision.nroDocumentoDestinatario);
                if (oGuiaRemision.tipoDocumentoDestinatario != null) oCommand.Parameters.AddWithValue("@Ca06_IdCliente", oGuiaRemision.tipoDocumentoDestinatario);
                if (oGuiaRemision.razonSocialDestinatario != null) oCommand.Parameters.AddWithValue("@GRTr_NombresCliente", oGuiaRemision.razonSocialDestinatario);
                oCommand.Parameters.AddWithValue("@GRTr_TransbordoProgramado", string.IsNullOrWhiteSpace(oGuiaRemision.esTransbordoProgramado) ? 0 : 1 );
                if (oGuiaRemision.pesoBruto != 0) oCommand.Parameters.AddWithValue("@GRTr_PesoBruto", oGuiaRemision.pesoBruto);
                if (oGuiaRemision.unidadPesoBruto != null) oCommand.Parameters.AddWithValue("@Ca03_IdPesoBruto", oGuiaRemision.unidadPesoBruto);
                if (oGuiaRemision.numeroBultos != 0) oCommand.Parameters.AddWithValue("@GRTr_NroBulto", oGuiaRemision.numeroBultos);
                if (oGuiaRemision.fechaInicioTrasladoPrivado != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                {
                    DateTime fechaInicioTrasladoPrivado = DateTime.ParseExact(oGuiaRemision.fechaInicioTrasladoPrivado, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@GRTr_FechaInicioTraslado", fechaInicioTrasladoPrivado);
                }
                //if (oGuiaRemision.fechaEntregaBienesEmpresaTransporte != rngMax.ToString("dd/MM/yyyy HH:mm:ss"))
                //{
                //    DateTime fechaEntregaBienesEmpresaTransporte = DateTime.ParseExact(oGuiaRemision.fechaEntregaBienesEmpresaTransporte, "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //    oCommand.Parameters.AddWithValue("@GRTr_FechaEntregaBienes", fechaEntregaBienesEmpresaTransporte);
                //}
                if (oGuiaRemision.esPagadorFlete != null) oCommand.Parameters.AddWithValue("@GRTr_IndicadorPagadorFlete", oGuiaRemision.esPagadorFlete);
                //if (oGuiaRemision.TipoEvento != null) oCommand.Parameters.AddWithValue("@GRTr_TipoEvento", oGuiaRemision.TipoEvento);
                if (oGuiaRemision.nroDocumentoEmpresaTransporte != null) oCommand.Parameters.AddWithValue("@Tran_IdTransportista", oGuiaRemision.nroDocumentoEmpresaTransporte);
                if (oGuiaRemision.razonSocialEmpresaTransporte != null) oCommand.Parameters.AddWithValue("@GRTr_RazonSocialTransportista", oGuiaRemision.razonSocialEmpresaTransporte);
                //if (oGuiaRemision.registroMTC != null) oCommand.Parameters.AddWithValue("@GRTr_RegistroMTC", oGuiaRemision.registroMTC);
                if (oGuiaRemision.transportistaCodigoEntidadAutorizadora != null) oCommand.Parameters.AddWithValue("@GRTr_EntidadEmisoraAutorizacion", oGuiaRemision.transportistaCodigoEntidadAutorizadora);
                if (oGuiaRemision.transportistaNumeroAutorizacion != null) oCommand.Parameters.AddWithValue("@GRTr_NumeroAutorizacion", oGuiaRemision.transportistaNumeroAutorizacion);
                if (oGuiaRemision.tipoDocumentoEmpresaTransporte != null) oCommand.Parameters.AddWithValue("@Ca06_IdTransportista", oGuiaRemision.tipoDocumentoEmpresaTransporte);
                if (oGuiaRemision.ubigeoPuntoPartida != null) oCommand.Parameters.AddWithValue("@Ca04_IdPuntoPartida", oGuiaRemision.ubigeoPuntoPartida);
                if (oGuiaRemision.direccionPuntoPartida != null) oCommand.Parameters.AddWithValue("@GRTr_DireccionPuntoPartida", oGuiaRemision.direccionPuntoPartida);
                if (oGuiaRemision.ubigeoPuntoLlegada != null) oCommand.Parameters.AddWithValue("@Ca04_IdPuntoLlegada", oGuiaRemision.ubigeoPuntoLlegada);
                if (oGuiaRemision.direccionPuntoLlegada != null) oCommand.Parameters.AddWithValue("@GRTr_DireccionPuntoLlegada", oGuiaRemision.direccionPuntoLlegada);
                //if (oGuiaRemision.CodigoPuerto != null) oCommand.Parameters.AddWithValue("@GRem_CodigoPuerto", oGuiaRemision.CodigoPuerto);
                if (oGuiaRemision.email != null) oCommand.Parameters.AddWithValue("@GRTr_Correo", oGuiaRemision.email);
                oCommand.Parameters.AddWithValue("@GRTr_Usuario", oGuiaRemision.usuario);
                if (oGuiaRemision.Fecha != rngMax.ToString("dd-MM-yyyy HH:mm:ss"))
                {
                    DateTime fechaCreacion = DateTime.ParseExact(oGuiaRemision.Fecha, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                    oCommand.Parameters.AddWithValue("@GRTr_Fecha", fechaCreacion);
                }
                oCommand.Parameters.AddWithValue("@GRTr_Ip", oGuiaRemision.Ip);
                oCommand.Parameters.AddWithValue("@GRTr_Registro", 1);
                if (oGuiaRemision.Ca06_IdRemitente != null) oCommand.Parameters.AddWithValue("@Ca06_IdRemitente", oGuiaRemision.Ca06_IdRemitente);
                if (oGuiaRemision.Remi_idRemitente != null) oCommand.Parameters.AddWithValue("@Remi_idRemitente", oGuiaRemision.Remi_idRemitente);
                if (oGuiaRemision.RazonSocialRemitente != null) oCommand.Parameters.AddWithValue("@GRTr_RazonSocialRemitente", oGuiaRemision.RazonSocialRemitente);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);
            }
            return Guardado;
        }
        public bool GuardarSub(SqlConnection oConnection, string ruc, string serie, int numero,
            string tipoDocumentSubContrata, string nroDocumentoSubContrata, string razonSocialSubContrata)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionTransportistaSubContratador_Guardar", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (ruc != null) oCommand.Parameters.AddWithValue("@IdEmisor", ruc);
                if (serie != null) oCommand.Parameters.AddWithValue("@Serie", serie);
                if (numero != 0) oCommand.Parameters.AddWithValue("@Numero", numero);
                oCommand.Parameters.AddWithValue("@GTSb_Index", 1);
                if (nroDocumentoSubContrata != null) oCommand.Parameters.AddWithValue("@GTSb_NroDocumentoIdentidad", nroDocumentoSubContrata);
                if (tipoDocumentSubContrata != null) oCommand.Parameters.AddWithValue("@Ca06_IdSubContratador", tipoDocumentSubContrata);
                if (razonSocialSubContrata != null) oCommand.Parameters.AddWithValue("@GTSb_RazonSocialSubContratador", razonSocialSubContrata);

                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);

            }
            return Guardado;
        }
        public bool GuardarPagoTransporte(SqlConnection oConnection, string ruc, string serie, int numero, string nroDocIdentidad, string cat06_idpago, string razonSocialPagoServicio)
        {
            bool Guardado = true;

            using (SqlCommand oCommand = new SqlCommand("dbo.uspTransaccion_GuiaRemisionTransportistaPagoTransporte", oConnection))
            {
                oCommand.CommandType = CommandType.StoredProcedure;
                oCommand.Parameters.AddWithValue("@Accion", 1);
                if (ruc != null) oCommand.Parameters.AddWithValue("@IdEmisor", ruc);
                if (serie != null) oCommand.Parameters.AddWithValue("@Serie", serie);
                oCommand.Parameters.AddWithValue("@Numero", numero);
                oCommand.Parameters.AddWithValue("@GTST_Index", 1);
                if (nroDocIdentidad != null) oCommand.Parameters.AddWithValue("@GTST_NroDocumentoIdentidad", nroDocIdentidad);
                if (cat06_idpago != null) oCommand.Parameters.AddWithValue("@Ca06_IdPagoServicio", cat06_idpago);
                if (razonSocialPagoServicio != null) oCommand.Parameters.AddWithValue("@GTST_RazonSocialPagoServicio", razonSocialPagoServicio);


                int FilasAfectadas = oCommand.ExecuteNonQuery();

                Guardado = (FilasAfectadas != -1);
            }
            return Guardado;
        }

    }
}
