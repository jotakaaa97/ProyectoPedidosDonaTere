namespace TamalesDonaTere.Wpf.Infrastructure;

public class ApiException : Exception
{
    public ApiException(string mensaje) : base(mensaje) { }
}
