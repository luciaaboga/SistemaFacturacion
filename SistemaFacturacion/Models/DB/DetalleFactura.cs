using System;
using System.Collections.Generic;

namespace SistemaFacturacion.Models.DB;

public partial class DetalleFactura
{
    public int IdDetalleFactura { get; set; }

    public int? IdFactura { get; set; }

    public int? IdProducto { get; set; }

    public decimal? Precio { get; set; }

    public int? Cantidad { get; set; }

    public decimal? SubTotal { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual Producto? IdProductoNavigation { get; set; }

    public virtual Factura? IdFacturaNavigation { get; set; }
}
