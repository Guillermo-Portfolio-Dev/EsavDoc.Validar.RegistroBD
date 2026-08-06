using EsavDoc.Validar.BD.Be.Commons;
using System.Collections.Generic;

namespace EsavDoc.Validar.BD.Be.Factura
{
    public class beFacturaObj
    {
        public string MensajePop { get; set; }
        public string MensajeId { get; set; }
        public beFactura eCabecera { get; set; }
        public List<beFacturaGlobal> lGlobales { get; set; }
        public List<beFacturaDocumentoDespacho> lDocDespacho { get; set; }
        public List<beFacturaDocumentoAdicional> lDocAdicional { get; set; }
        public List<beFacturaOrdenCompra> lOrdenCompra { get; set; }
        public FacturaTotalModel eTotal { get; set; }
        public List<beFacturaDetalle> lDetalle { get; set; }
        public List<beFacturaDetalleTotal> lDetalleTotal { get; set; }
        public List<CampoAdicionalRegistroDetalle> lCampoAdicionalDetalle { get; set; }
        public List<beEmisorCampoAdicionalRegistro> lCampoAdicional { get; set; }
    }
}
