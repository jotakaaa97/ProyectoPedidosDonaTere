using System.Collections.ObjectModel;

namespace TamalesDonaTere.Wpf.Models;

public class GrupoProductos : ObservableCollection<Producto>
{
    public GrupoProductos(string nombre, IEnumerable<Producto> productos) : base(productos)
    {
        Nombre = nombre;
    }

    public string Nombre { get; }
}
