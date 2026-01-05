using Aplication.Mapping;
using Aplication.UseCases;
using Domain.Interfaces;
using Infraestructure.Data;
using Infraestructure.Repositorios;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// DB CONTEXT
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        b => b.MigrationsAssembly("Infraestructure")
    )
);

builder.Services.AddAutoMapper(cfg =>
{
    cfg.ShouldMapMethod = m => false;   // ? desactiva el mapeo de métodos
}, typeof(MappingProfile).Assembly);


// REPOSITORIOS
builder.Services.AddScoped<ICliente, ClienteRepositorio>();
builder.Services.AddScoped<IRepartidor, RepartidorRepositorio>();
builder.Services.AddScoped<IProducto, ProductoRepositorio>();
builder.Services.AddScoped<IAlmacen, AlmacenRepositorio>();
builder.Services.AddScoped<IPedido, PedidoRepositorio>();
builder.Services.AddScoped<IPedidoDetalle, PedidoDetalleRepositorio>();
builder.Services.AddScoped<IPago, PagoRepositorio>();
builder.Services.AddScoped<INotificacion, NotificacionRepositorio>();

// CASOS DE USO
builder.Services.AddScoped<CrearPedido>();
builder.Services.AddScoped<CrearAlmacen>();
builder.Services.AddScoped<CrearPedidoDetalle>();
builder.Services.AddScoped<CrearRepartidor>();
builder.Services.AddScoped<CrearPago>();
builder.Services.AddScoped<CrearCliente>();
builder.Services.AddScoped<CrearProducto>();
builder.Services.AddScoped<CrearNotificacion>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();
app.Run();
