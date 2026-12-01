using Entidades.Enums;
using Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Datos
{
    public class Libros_Datos
    {
        private readonly List<Libro> _libros;

        public Libros_Datos(CategoriaDatos categoriaDatos)
        {
            _libros = new List<Libro>();
            AgregarLibrosEjemplo(categoriaDatos);
        }

        public List<Libro> ObtenerTodos()
        {
            return _libros;
        }// fin ObtenerTodos

        public Libro? ObtenerPorId(Guid id)
        {
            foreach (Libro libro in _libros)
            {
                if (libro.Id == id)
                {
                    return libro;
                }
            }

            return null;
        }// fin ObtenerPorId

        public Libro Insertar(Libro nuevoLibro)
        {
            nuevoLibro.Id = Guid.NewGuid();
            _libros.Add(nuevoLibro);
            return nuevoLibro;
        }//

        public void Actualizar(Libro libroExistente, Libro datosNuevos)
        {
            libroExistente.Titulo = datosNuevos.Titulo;
            libroExistente.Autor = datosNuevos.Autor;
            libroExistente.Isbn = datosNuevos.Isbn;
            libroExistente.Formato = datosNuevos.Formato;
            libroExistente.CantidadPaginas = datosNuevos.CantidadPaginas;
            libroExistente.Categoria = datosNuevos.Categoria;
        }//

        public void Eliminar(Libro libro)
        {
            _libros.Remove(libro);
        }//

        #region MetodosInternos

        private void AgregarLibrosEjemplo(CategoriaDatos categoriaDatos)
        {
            InsertarInicial(categoriaDatos, new Libro
            {
                Titulo = "Cien años de soledad",
                Autor = "Gabriel García Márquez",
                Isbn = "9780307474728",
                Formato = FormatoLibro.Impreso,
                CantidadPaginas = 496,
                Categoria = CategoriaLibro.LiteraturaYFiccion
            });

            InsertarInicial(categoriaDatos, new Libro
            {
                Titulo = "Don Quijote de la Mancha",
                Autor = "Miguel de Cervantes",
                Isbn = "9788420412146",
                Formato = FormatoLibro.Digital,
                CantidadPaginas = 1345,
                Categoria = CategoriaLibro.LiteraturaYFiccion
            });

            InsertarInicial(categoriaDatos, new Libro
            {
                Titulo = "El Club de las 5 AM",
                Autor = "Robin Sharman",
                Isbn = "9788499089508",
                Formato = FormatoLibro.Impreso,
                CantidadPaginas = 218,
                Categoria = CategoriaLibro.LiteraturaYFiccion
            });

            
        }//fn AgregarLibrosEjemplo

        //Enlazamos los libros con sus  categorías
        private void InsertarInicial(CategoriaDatos categoriaDatos, Libro libro)
        {
            libro.Id = Guid.NewGuid();
            _libros.Add(libro);

            foreach (Categoria categoria in categoriaDatos.ObtenerTodas())
            {
                //Si el código de la categoría coincide con el código de la categoría del libro, agregamos el libro a la lista de libros de esa categoría
                if (categoria.Codigo == libro.Categoria)
                {
                    categoria.Libros.Add(libro);
                    break;
                }
            }
        }// fin InsertarInicial

        #endregion
    }
}
