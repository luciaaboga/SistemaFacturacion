using System.Collections.Generic;
using SistemaFacturacion.Models.DB;

namespace SistemaFacturacion.Models
{
    public class BuscarFacturasViewModel
    {
        public List<Factura> FacturasEncontradas { get; set; }
        public int? IdFacturaBuscada { get; set; }
    }
}