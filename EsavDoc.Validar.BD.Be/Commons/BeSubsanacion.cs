using System.Collections.Generic;

namespace EsavDoc.Validar.BD.Be.Commons
{
    public class BeSubsanacion
    {
        public int? Estado { get; set; }
        public int? Indicador { get; set; }
        public List<BeNotasSubsanacion> Notas { get; set; }
    }
}
