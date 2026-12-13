namespace PedidosDonaTere.Api.Entities;

public partial class Clientes
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Telefono { get; set; } = null!;

    public bool Activo { get; set; } = true;

    public virtual ICollection<Pedidos> Pedidos { get; set; } = new List<Pedidos>();
}
