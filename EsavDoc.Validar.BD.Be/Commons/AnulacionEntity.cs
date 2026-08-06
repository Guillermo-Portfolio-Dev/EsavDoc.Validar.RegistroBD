
using Microsoft.Azure.Cosmos.Table;
using System;

namespace EsavDoc.Validar.BD.Be.Commons
{
    public class AnulacionEntity
    {
        public string Correlativo { get; set; }
        public DateTime FechaRecepcion { get; set; }
        public DynamicTableEntity EntidadOriginal { get; set; }
    }
}
