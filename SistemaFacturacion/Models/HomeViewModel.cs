using SistemaFacturacion.Models.DB;

namespace SistemaFacturacion.Models
{
    public class HomeViewModel
    {
        public decimal VentasDelDia { get; set; }
        public decimal VentasDelMes { get; set; }
        public List<Producto> ProductosMasVendidos { get; set; }
    }
}