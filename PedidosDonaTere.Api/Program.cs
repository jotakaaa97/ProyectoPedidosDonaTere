using PedidosDonaTere.Api.Data;
using PedidosDonaTere.Api.Repositories;
using PedidosDonaTere.Api.Services;
using PedidosDonaTere.Api.Validators;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// Registrar el contexto para inyeccion de dependencias
var cs = builder.Configuration.GetConnectionString("PedidosDonaTereConnectionString");
//REGISTRAR UN CONTEXTO PARA INYECCION 
builder.Services.AddDbContext<PedidosDonaTereContext>(options =>
    options.UseMySql(cs, ServerVersion.AutoDetect(cs)));

// Repositorio generico
// el scoped se crea 1 vez por petición HTTP y se destruye cuando la petición termina.
builder.Services.AddScoped(typeof(Repository<>));

// Servicios
// el transient se crea nuevo cada vez que alguien lo pide y se destruye al terminar la petición.
builder.Services.AddTransient<CategoriaService>();
builder.Services.AddTransient<ProductoService>();
builder.Services.AddTransient<ClienteService>();
builder.Services.AddTransient<PedidoService>();
builder.Services.AddTransient<ReporteService>();

// Validadores que consultan la base de datos
builder.Services.AddTransient<NewCategoriaValidator>();
builder.Services.AddTransient<EditCategoriaValidator>();
builder.Services.AddTransient<DeleteCategoriaValidator>();
builder.Services.AddTransient<NewProductoValidator>();
builder.Services.AddTransient<EditProductoValidator>();
builder.Services.AddTransient<NewClienteValidator>();
builder.Services.AddTransient<EditClienteValidator>();
builder.Services.AddTransient<NewPedidoValidator>();
builder.Services.AddTransient<EditPedidoEstadoValidator>();

var app = builder.Build();
app.MapControllers();

app.Run();

// el singleton  se crea 1 vez y vive hasta que se apaga la aplicación (aquí no usamos).
