using EsavDoc.Validar.BD.Be.Commons;
using System;
using System.Collections.Generic;

namespace EsavDoc.Validar.BD.Be.DocumentoCobranza
{
    public class beDocumentoCobranzaObj
    {
        public string MensajePop { get; set; }
        public string MensajeId { get; set; }
        public Guid LockToken { get; set; }
        public beDocumentoCobranza eCabecera { get; set; }
        public List<beDocumentoCobranzaDetalle> lDetalle { get; set; }
        public List<beDocumentoCobranzaDocumentoDespacho> lDocDespacho { get; set; }
        public List<beDocumentoCobranzaOrdenCompra> lOrdenCompra { get; set; }
        public DocumentoCobranzaTotal eTotal { get; set; }
        public List<beEmisorCampoAdicionalRegistro> lCampoAdicional { get; set; }
    }
}
