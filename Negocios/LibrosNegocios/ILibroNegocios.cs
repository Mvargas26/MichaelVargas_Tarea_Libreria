using Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Negocios.LibrosNegocios
{
    public interface ILibroNegocios
    {
        List<Libro> ObtenerTodos();
        Libro? ObtenerPorId(Guid id);
        Libro? ObtenerPorIsbn(string isbn);
        Libro Crear(Libro nuevoLibro);
        bool Actualizar(Libro libroActualizado);
        bool Eliminar(Guid id);

    }//fn interface
}//namespace
