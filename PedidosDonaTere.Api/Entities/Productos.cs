namespace PedidosDonaTere.Api.Entities;

public partial class Productos
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal Precio { get; set; }

    public int CategoriaId { get; set; }

    // Disponibilidad del dia (se activa o desactiva a dario)
    // por si hoy no hay pastel pero mañana si
    public bool Disponible { get; set; } = true;

    // Baja logica: si es false, el producto ya no se vende,
    // pero NO se borra de la BD para q no se rompan los pedidos antiguos
    public bool Activo { get; set; } = true;

    public virtual Categorias Categoria { get; set; } = null!;
}
