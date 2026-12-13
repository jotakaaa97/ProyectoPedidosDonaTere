namespace PedidosDonaTere.Api.Entities;

public partial class DetallesPedido
{
    public int Id { get; set; }

    public int PedidoId { get; set; }

    public int ProductoId { get; set; }

    public int Cantidad { get; set; }

    //Precio del producto al momento de hacer el pedido
    public decimal PrecioUnitario { get; set; }

    public virtual Pedidos Pedido { get; set; } = null!;

    public virtual Productos Producto { get; set; } = null!;
}
