using SistemaFacturacion.Models.DB;

namespace SistemaFacturacion.Models
{
    public class CrearFacturaViewModel
    {
        public Factura Factura { get; set; }
        public List<DetalleFactura> ProductosEnFactura { get; set; }
        public List<Producto> TodosLosProductos { get; set; }
    }
}