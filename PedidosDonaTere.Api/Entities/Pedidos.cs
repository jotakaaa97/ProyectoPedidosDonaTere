using PedidosDonaTere.Core;
using PedidosDonaTere.Api.Common;
namespace PedidosDonaTere.Api.Entities;

public partial class Pedidos
{
    public int Id { get; set; }

    public int ClienteId { get; set; }

    public DateTime FechaRegistro { get; set; }

    public DateTime FechaEntrega { get; set; }

    public bool Pagado { get; set; }

    public string Estado { get; set; } = EstadoPedido.Pendiente;

    public decimal Total { get; set; }

    public virtual Clientes Cliente { get; set; } = null!;

    public virtual ICollection<DetallesPedido> Detalles { get; set; } = new List<DetallesPedido>();
}
