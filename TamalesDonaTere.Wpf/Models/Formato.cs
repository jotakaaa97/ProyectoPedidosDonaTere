using System.Globalization;

namespace TamalesDonaTere.Wpf.Models;

public static class Formato
{
    private static readonly CultureInfo Cultura = ObtenerCultura();

    private static CultureInfo ObtenerCultura()
    {
        try { return new CultureInfo("es-MX"); }
        catch (CultureNotFoundException) { return CultureInfo.CurrentCulture; }
    }

    public static string Dinero(decimal valor) => valor.ToString("C2", Cultura);

    public static string FechaCorta(DateTime fecha) => fecha.ToString("ddd d 'de' MMM", Cultura);

    public static string FechaLarga(DateTime fecha) => fecha.ToString("dddd d 'de' MMMM", Cultura);
}
