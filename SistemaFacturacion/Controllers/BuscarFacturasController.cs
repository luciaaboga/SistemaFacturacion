using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Models;
using SistemaFacturacion.Models.DB;
using Rotativa.AspNetCore;

namespace SistemaFacturacion.Controllers
{
    public class BuscarFacturasController : Controller
    {
        private readonly DbsistemaVentaContext _context;

        public BuscarFacturasController(DbsistemaVentaContext context)
        {
            _context = context;
        }

        // GET: BuscarFacturas?idFactura=X
        public async Task<IActionResult> Index(int? idFactura)
        {
            var viewModel = new BuscarFacturasViewModel
            {
                IdFacturaBuscada = idFactura,
                FacturasEncontradas = new List<Factura>()
            };

            if (idFactura.HasValue)
            {
                // Busca una factura específica y carga sus detalles
                var factura = await _context.Factura
                                            .Include(f => f.DetalleFactura)
                                            .ThenInclude(d => d.IdProductoNavigation) // Carga los datos del producto
                                            .FirstOrDefaultAsync(f => f.IdFactura == idFactura);

                if (factura != null)
                {
                    viewModel.FacturasEncontradas.Add(factura);
                }
            }
            else
            {
                // Si no se especifica un ID, muestra todas las facturas
                viewModel.FacturasEncontradas = await _context.Factura
                                                            .Include(f => f.DetalleFactura)
                                                            .ThenInclude(d => d.IdProductoNavigation)
                                                            .OrderByDescending(f => f.FechaRegistro)
                                                            .ToListAsync();
            }

            return View(viewModel);
        }

        /** GET: BuscarFacturas/GenerarPDF/5
        public async Task<IActionResult> GenerarPDF(int id)
        {
            var factura = await _context.Factura
                                        .Include(f => f.DetalleFactura)
                                        .ThenInclude(d => d.IdProductoNavigation)
                                        .FirstOrDefaultAsync(f => f.IdFactura == id);

            if (factura == null)
            {
                return NotFound();
            }

            // Aquí se genera el PDF usando la vista 'FacturaPDF.cshtml'
            return new ViewAsPdf("FacturaPDF", factura)
            {
                FileName = $"Factura_{factura.IdFactura}.pdf"
            };
        }**/
    }
}