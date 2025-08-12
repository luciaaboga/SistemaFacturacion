using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaFacturacion.Models;
using SistemaFacturacion.Models.DB;

namespace SistemaFacturacion.Controllers
{
    public class FacturasController : Controller
    {
        private readonly DbsistemaVentaContext _context;

        public FacturasController(DbsistemaVentaContext context)
        {
            _context = context;
        }

        // GET: Facturas (esta será la vista de creación de factura)
        public async Task<IActionResult> Index()
        {
            var todosLosProductos = await _context.Productos.ToListAsync();

            var viewModel = new CrearFacturaViewModel
            {
                Factura = new Factura(),
                ProductosEnFactura = new List<DetalleFactura>(), // Una factura vacía para empezar
                TodosLosProductos = todosLosProductos
            };

            return View(viewModel);
        }

        // POST: Facturas/FinalizarFactura
        [HttpPost]
        public async Task<IActionResult> FinalizarFactura([FromBody] CrearFacturaViewModel model)
        {
            if (model.ProductosEnFactura == null || model.ProductosEnFactura.Count == 0)
            {
                return BadRequest("La factura no tiene productos.");
            }

            var factura = model.Factura;
            factura.FechaRegistro = DateTime.Now;
            _context.Factura.Add(factura);
            await _context.SaveChangesAsync();

            foreach (var detalleFactura in model.ProductosEnFactura)
            {
                detalleFactura.IdFactura = factura.IdFactura;
                _context.DetalleFactura.Add(detalleFactura);

                var productoDB = await _context.Productos.FindAsync(detalleFactura.IdProducto);
                if (productoDB != null)
                {
                    productoDB.Stock -= detalleFactura.Cantidad.GetValueOrDefault();
                    _context.Productos.Update(productoDB);
                }
            }

            await _context.SaveChangesAsync();

            return Json(new { success = true, idFactura = factura.IdFactura });
        }
    }
}
