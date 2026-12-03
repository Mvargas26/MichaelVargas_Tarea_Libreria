using Datos;
using Entidades.Enums;
using Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocios.CategoriasNegocios
{
    public class CategoriaNegocios : ICategoriaNegocios
    {
        private readonly CategoriaDatos _categoriaDatos;

        public CategoriaNegocios(CategoriaDatos categoriaDatos)
        {
            _categoriaDatos = categoriaDatos;
        }

        public List<Categoria> ObtenerTodas()
        {
            return _categoriaDatos.ObtenerTodas();
        }// fn ObtenerTodas

        public Categoria? ObtenerPorCodigo(CategoriaLibro codigoCategoria)
        {
            if (!Enum.IsDefined(typeof(CategoriaLibro), codigoCategoria))
            {
                throw new ArgumentException("La categoría especificada no es válida.");
            }

            List<Categoria> categorias = _categoriaDatos.ObtenerTodas();

            foreach (Categoria categoria in categorias)
            {
                if (categoria.Codigo == codigoCategoria)
                {
                    return categoria;
                }
            }

            return null;
        }// fn ObtenerPorCodigo

        public List<Libro> ObtenerLibrosPorCategoria(CategoriaLibro codigoCategoria)
        {
            Categoria? categoria = ObtenerPorCodigo(codigoCategoria);

            if (categoria == null)
            {
                return new List<Libro>();
            }

            return categoria.Libros;
        }// fn ObtenerLibrosPorCategoria

    }//fn class
}//fn namespace
