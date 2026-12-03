using Datos;
using Entidades.Enums;
using Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Negocios.LibrosNegocios
{
    public class LibroNegocios : ILibroNegocios
    {
        private readonly Libros_Datos _librosDatos;
        private readonly CategoriaDatos _categoriaDatos;

        public LibroNegocios(Libros_Datos librosDatos, CategoriaDatos categoriaDatos)
        {
            _librosDatos = librosDatos;
            _categoriaDatos = categoriaDatos;
        }

        public List<Libro> ObtenerTodos()
        {
            return _librosDatos.ObtenerTodos();
        }//fn ObtenerTodos

        public Libro? ObtenerPorId(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("El identificador del libro no es válido.");
            }

            return _librosDatos.ObtenerPorId(id);
        }//fn ObtenerPorId

        public Libro? ObtenerPorIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
            {
                throw new ArgumentException("El ISBN es obligatorio.");
            }

            string isbnLimpio = isbn.Trim();
            List<Libro> libros = _librosDatos.ObtenerTodos();

            foreach (Libro libro in libros)
            {
                if (libro.Isbn == isbnLimpio)
                {
                    return libro;
                }
            }

            return null;
        }//fn ObtenerPorIsbn

        public Libro Crear(Libro nuevoLibro)
        {
            ValidarLibro(nuevoLibro);
            ValidarIsbnUnico(nuevoLibro.Isbn, null);

            Categoria categoriaDestino = ObtenerCategoriaValida(nuevoLibro.Categoria);

            nuevoLibro.Titulo = nuevoLibro.Titulo.Trim();
            nuevoLibro.Autor = nuevoLibro.Autor.Trim();
            nuevoLibro.Isbn = nuevoLibro.Isbn.Trim();

            Libro libroCreado = _librosDatos.Insertar(nuevoLibro);
            categoriaDestino.Libros.Add(libroCreado);

            return libroCreado;
        }//fn Crear

        public bool Actualizar(Libro libroActualizado)
        {
            if (libroActualizado == null || libroActualizado.Id == Guid.Empty)
            {
                throw new ArgumentException("Debe indicar un identificador válido para actualizar el libro.");
            }

            Libro? libroExistente = _librosDatos.ObtenerPorId(libroActualizado.Id);
            if (libroExistente == null)
            {
                return false;
            }

            ValidarLibro(libroActualizado);
            ValidarIsbnUnico(libroActualizado.Isbn, libroActualizado.Id);

            Categoria categoriaNueva = ObtenerCategoriaValida(libroActualizado.Categoria);

            // Si la categoría ha cambiado, actualizar la relación con las categorías
            if (libroExistente.Categoria != libroActualizado.Categoria)
            {
                Categoria categoriaAnterior = ObtenerCategoriaValida(libroExistente.Categoria);
                categoriaAnterior.Libros.Remove(libroExistente);
                categoriaNueva.Libros.Add(libroExistente);
            }

            libroActualizado.Titulo = libroActualizado.Titulo.Trim();
            libroActualizado.Autor = libroActualizado.Autor.Trim();
            libroActualizado.Isbn = libroActualizado.Isbn.Trim();

            _librosDatos.Actualizar(libroExistente, libroActualizado);

            return true;
        }//fn Actualizar

        public bool Eliminar(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("El identificador del libro no es válido.");
            }

            Libro? libroExistente = _librosDatos.ObtenerPorId(id);
            if (libroExistente == null)
            {
                return false;
            }

            Categoria categoriaActual = ObtenerCategoriaValida(libroExistente.Categoria);
            categoriaActual.Libros.Remove(libroExistente);

            _librosDatos.Eliminar(libroExistente);

            return true;
        }//fn Eliminar

        #region MetodosInternos

        private void ValidarLibro(Libro libro)
        {
            if (libro == null)
            {
                throw new ArgumentException("Los datos del libro son obligatorios.");
            }

            if (string.IsNullOrWhiteSpace(libro.Titulo))
            {
                throw new ArgumentException("El título del libro es obligatorio.");
            }

            string tituloLimpio = libro.Titulo.Trim();
            if (tituloLimpio.Length < 3 || tituloLimpio.Length > 100)
            {
                throw new ArgumentException("El título debe tener entre 3 y 100 caracteres.");
            }

            if (!Regex.IsMatch(tituloLimpio, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]+$"))
            {
                throw new ArgumentException("El título solo debe contener caracteres alfanuméricos.");
            }

            if (string.IsNullOrWhiteSpace(libro.Autor))
            {
                throw new ArgumentException("El autor es obligatorio.");
            }

            string autorLimpio = libro.Autor.Trim();
            if (autorLimpio.Length < 3 || autorLimpio.Length > 100)
            {
                throw new ArgumentException("El autor debe tener entre 3 y 100 caracteres.");
            }

            if (!Regex.IsMatch(autorLimpio, @"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]+$"))
            {
                throw new ArgumentException("El autor solo debe contener caracteres alfanuméricos.");
            }

            if (string.IsNullOrWhiteSpace(libro.Isbn))
            {
                throw new ArgumentException("El ISBN es obligatorio.");
            }

            string isbnLimpio = libro.Isbn.Trim();
            if (!Regex.IsMatch(isbnLimpio, @"^(\d{10}|\d{13})$"))
            {
                throw new ArgumentException("El ISBN debe ser una cadena numérica de exactamente 10 o 13 dígitos.");
            }

            if (!Enum.IsDefined(typeof(FormatoLibro), libro.Formato))
            {
                throw new ArgumentException("El formato del libro debe ser Impreso (1) o Digital (2).");
            }

            if (libro.CantidadPaginas < 1 || libro.CantidadPaginas > 5000)
            {
                throw new ArgumentException("La cantidad de páginas debe estar en el rango de 1 a 5000.");
            }

            if (!Enum.IsDefined(typeof(CategoriaLibro), libro.Categoria))
            {
                throw new ArgumentException("La categoría seleccionada no existe.");
            }
        }//fn ValidarLibro

        private void ValidarIsbnUnico(string isbn, Guid? idLibroActual)
        {
            string isbnLimpio = isbn.Trim();
            List<Libro> libros = _librosDatos.ObtenerTodos();

            foreach (Libro libro in libros)
            {
                if (libro.Isbn == isbnLimpio)
                {
                    if (idLibroActual == null || libro.Id != idLibroActual.Value)
                    {
                        throw new InvalidOperationException("Ya existe otro libro registrado con el mismo ISBN.");
                    }
                }
            }
        }//fn ValidarIsbnUnico

        private Categoria ObtenerCategoriaValida(CategoriaLibro codigoCategoria)
        {
            List<Categoria> categorias = _categoriaDatos.ObtenerTodas();

            foreach (Categoria categoria in categorias)
            {
                if (categoria.Codigo == codigoCategoria)
                {
                    return categoria;
                }
            }

            throw new ArgumentException("No se encontró la categoría especificada en el sistema.");
        }//f ObtenerCategoriaValida
        
        
        #endregion
    }
}
