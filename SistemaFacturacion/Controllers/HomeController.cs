using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Models;
using SistemaFacturacion.Models.DB;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaFacturacion.Controllers
{
    public class HomeController : Controller
    {
        private readonly DbsistemaVentaContext _context;

        public HomeController(DbsistemaVentaContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Obtener ventas del día
            var fechaHoy = DateTime.Today;
            var ventasDelDia = await _context.Factura
                .Where(f => f.FechaRegistro.HasValue && f.FechaRegistro.Value.Date == fechaHoy.Date)
                .SumAsync(f => f.MontoTotal) ?? 0;

            // Obtener ventas del mes
            var fechaHaceUnMes = DateTime.Now.AddMonths(-1);
            var ventasDelMes = await _context.Factura
                .Where(f => f.FechaRegistro.HasValue && f.FechaRegistro.Value.Date >= fechaHaceUnMes.Date)
                .SumAsync(f => f.MontoTotal) ?? 0;

            // Obtener productos más vendidos del mes
            var productosMasVendidos = await _context.DetalleFactura
                .Where(d => d.IdFacturaNavigation.FechaRegistro >= fechaHaceUnMes)
                .GroupBy(d => d.IdProductoNavigation.Nombre)
                .Select(g => new Producto
                {
                    Nombre= g.Key,
                    Stock = g.Sum(d => d.Cantidad.GetValueOrDefault())
                })
                .OrderByDescending(pv => pv.Stock)
                .Take(5) // Mostrar los 5 más vendidos en la vista principal
                .ToListAsync();

            var viewModel = new HomeViewModel
            {
                VentasDelDia = ventasDelDia,
                VentasDelMes = ventasDelMes,
                ProductosMasVendidos = productosMasVendidos
            };

            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}