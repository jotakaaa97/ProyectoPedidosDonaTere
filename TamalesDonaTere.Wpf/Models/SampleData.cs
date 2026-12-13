namespace TamalesDonaTere.Wpf.Models;


public static class SampleData
{
    public static List<Cliente> Clientes => new()
    {
        new() { Id = 1, Nombre = "María López", Telefono = "844 123 4567" },
        new() { Id = 2, Nombre = "Juan Pérez", Telefono = "844 765 4321" },
        new() { Id = 3, Nombre = "Lupita Ramírez", Telefono = "844 555 0101" }
    };

    public static List<Pedido> Pedidos => new()
    {
        new()
        {
            Id = 1, ClienteNombre = "María López", ClienteTelefono = "844 123 4567",
            FechaEntrega = DateTime.Today.AddDays(1), Estado = EstadoPedido.Pendiente, Pagado = false, Total = 360,
            Detalles = new()
            {
                new() { Producto = "Tamal de rajas con queso", Cantidad = 12, PrecioUnitario = 25 },
                new() { Producto = "Atole (litro)", Cantidad = 2, PrecioUnitario = 45 }
            }
        },
        new()
        {
            Id = 2, ClienteNombre = "Juan Pérez", ClienteTelefono = "844 765 4321",
            FechaEntrega = DateTime.Today.AddDays(3), Estado = EstadoPedido.Pendiente, Pagado = true, Total = 180,
            Detalles = new() { new() { Producto = "Pastelito de fresa", Cantidad = 10, PrecioUnitario = 18 } }
        }
    };

    public static List<GrupoProductos> Grupos => new()
    {
        new("Tamales", new[]
        {
            new Producto { Id = 1, Nombre = "Tamal de rajas con queso", Precio = 25, CategoriaNombre = "Tamales", Disponible = true },
            new Producto { Id = 2, Nombre = "Tamal dulce", Precio = 20, CategoriaNombre = "Tamales", Disponible = true }
        }),
        new("Pastelitos", new[]
        {
            new Producto { Id = 4, Nombre = "Pastelito de piña", Precio = 18, CategoriaNombre = "Pastelitos", Disponible = false },
            new Producto { Id = 5, Nombre = "Pastelito de fresa", Precio = 18, CategoriaNombre = "Pastelitos", Disponible = true }
        })
    };

    public static List<ProductoCantidad> Resumen => new()
    {
        new() { Producto = "Tamal de rajas con queso", TotalPiezas = 24 },
        new() { Producto = "Atole (litro)", TotalPiezas = 6 }
    };
}
