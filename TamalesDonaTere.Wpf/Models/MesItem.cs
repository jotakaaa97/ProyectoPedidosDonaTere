namespace TamalesDonaTere.Wpf.Models;

public class MesItem
{
    public MesItem(int numero, string nombre)
    {
        Numero = numero;
        Nombre = nombre;
    }

    public int Numero { get; }
    public string Nombre { get; }

    public static List<MesItem> Todos() => new()
    {
        new(1, "Enero"), new(2, "Febrero"), new(3, "Marzo"), new(4, "Abril"),
        new(5, "Mayo"), new(6, "Junio"), new(7, "Julio"), new(8, "Agosto"),
        new(9, "Septiembre"), new(10, "Octubre"), new(11, "Noviembre"), new(12, "Diciembre")
    };
}
