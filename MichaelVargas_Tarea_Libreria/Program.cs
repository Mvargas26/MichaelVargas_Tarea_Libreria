using Negocios;
using System.Text.Json.Serialization;

WebApplicationBuilder constructorAplicacion = WebApplication.CreateBuilder(args);

constructorAplicacion.Services.AddControllers()
    .AddJsonOptions(opciones =>
    {
        opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

constructorAplicacion.Services.AddEndpointsApiExplorer();
constructorAplicacion.Services.AddSwaggerGen();

constructorAplicacion.Services.AgregarServiciosNegocios();

WebApplication aplicacion = constructorAplicacion.Build();

if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}

aplicacion.UseAuthorization();

aplicacion.MapControllers();

aplicacion.Run();