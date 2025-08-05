using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TrackingComercial.Models
{
    public class ReporteDTO
    {
        public string Producto { get; set; }
        public decimal VentasAnioAnterior { get; set; }
        public decimal VentasAnioActual { get; set; }
        public decimal Porcentaje { get; set; }
        public string Color { get; set; }
    }

}