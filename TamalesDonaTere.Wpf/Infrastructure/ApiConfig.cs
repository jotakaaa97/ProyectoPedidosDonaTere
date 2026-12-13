namespace TamalesDonaTere.Wpf.Infrastructure;

public static class ApiConfig
{

    public static string BaseUrl =>
        Environment.GetEnvironmentVariable("DONATERE_API_URL") ?? "http://localhost:5080/";
}
