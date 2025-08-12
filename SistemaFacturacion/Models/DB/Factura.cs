using System;
using System.Collections.Generic;

namespace SistemaFacturacion.Models.DB;

public partial class Factura
{
    public int IdFactura { get; set; }
    public string? NumeroFactura { get; set; }

    public decimal? MontoPago { get; set; }

    public decimal? MontoCambio { get; set; }

    public decimal? MontoTotal { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public virtual ICollection<DetalleFactura> DetalleFactura { get; set; } = new List<DetalleFactura>();
}
