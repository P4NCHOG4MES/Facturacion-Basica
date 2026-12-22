using Inventario.Endpoints;
using Inventario.Servicios;

var builder = WebApplication.CreateBuilder(args);

// Los datos se guardan en Datos/productos.json (la primera vez se crea con productos de ejemplo)
var archivoDatos = Path.Combine(builder.Environment.ContentRootPath, "Datos", "productos.json");
builder.Services.AddSingleton(new ProductoRepositorio(archivoDatos));
builder.Services.AddProblemDetails();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler();
}

app.UseHttpsRedirection();
app.UseDefaultFiles();   // sirve wwwroot/index.html en "/"
app.UseStaticFiles();
app.MapProductos();

app.Run();
