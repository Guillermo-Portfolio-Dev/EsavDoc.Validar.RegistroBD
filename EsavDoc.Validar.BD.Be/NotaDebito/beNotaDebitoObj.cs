using EsavDoc.Validar.BD.Be.Commons;
using System.Collections.Generic;

namespace EsavDoc.Validar.BD.Be.NotaDebito
{
    public class beNotaDebitoObj
    {
        public string MensajePop { get; set; }
        public string MensajeId { get; set; }
        public beNotaDebito eCabecera { get; set; }
        public beNotaDebitoImpuesto eTotal { get; set; }
        public List<beNotaDebitoDetalle> lDetalle { get; set; }
        public List<beEmisorCampoAdicionalRegistro> lCampoAdicional { get; set; }
        public List<beNotaDebitoGlobal> lGlobales { get; set; }
    }
}
