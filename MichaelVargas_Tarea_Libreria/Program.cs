WebApplicationBuilder constructorAplicacion = WebApplication.CreateBuilder(args);

constructorAplicacion.Services.AddControllers();
constructorAplicacion.Services.AddEndpointsApiExplorer();
constructorAplicacion.Services.AddSwaggerGen();

WebApplication aplicacion = constructorAplicacion.Build();

if (aplicacion.Environment.IsDevelopment())
{
    aplicacion.UseSwagger();
    aplicacion.UseSwaggerUI();
}

aplicacion.UseAuthorization();

aplicacion.MapControllers();

aplicacion.Run();