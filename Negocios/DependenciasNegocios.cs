using Datos;
using Microsoft.Extensions.DependencyInjection;
using Negocios.CategoriasNegocios;
using Negocios.LibrosNegocios;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocios
{
    public static class DependenciasNegocios
    {
        public static IServiceCollection AgregarServiciosNegocios(this IServiceCollection servicios)
        {
            servicios.AddSingleton<CategoriaDatos>();
            servicios.AddSingleton<Libros_Datos>();

            servicios.AddScoped<ICategoriaNegocios, CategoriaNegocios>();
            servicios.AddScoped<ILibroNegocios, LibroNegocios>();

            return servicios;
        }
    }
}
