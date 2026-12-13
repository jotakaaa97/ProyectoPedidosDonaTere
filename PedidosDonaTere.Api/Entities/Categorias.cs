namespace PedidosDonaTere.Api.Entities;

public partial class Categorias
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public bool Activo { get; set; } = true;

    public virtual ICollection<Productos> Productos { get; set; } = new List<Productos>();
}
