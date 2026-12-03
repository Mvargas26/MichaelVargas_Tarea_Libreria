using Entidades.Enums;
using Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocios.CategoriasNegocios
{
    public interface ICategoriaNegocios
    {
        List<Categoria> ObtenerTodas();
        Categoria? ObtenerPorCodigo(CategoriaLibro codigoCategoria);
        List<Libro> ObtenerLibrosPorCategoria(CategoriaLibro codigoCategoria);
   
    }// fn class
}//fn namespace
