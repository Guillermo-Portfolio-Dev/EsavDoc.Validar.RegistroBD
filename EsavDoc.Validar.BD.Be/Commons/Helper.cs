using System;

namespace EsavDoc.Validar.BD.Be.Commons
{
    public class Helper
    {
        public int Accion { get; set; }
        public string UBLVersionID { get; set; }
        public string CustomizationID { get; set; }
        public string Usuario { get; set; }
        //public DateTime? Fecha { get; set; } = DateTime.MinValue;
        public string Ip { get; set; }
        public int Registro { get; set; }
        public bool Estado { get; set; }
        public decimal Tipocambio { get; set; }
        public string TipoDocumentoDescripcion { get; set; }
        public string MonedaDescripcion { get; set; }
        public string MonedaSimbolo { get; set; }
        public string DigestValue { get; set; }
        public Configuracion Configuracion { get; set; }
    }
}
