using Entidades.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entidades.Modelos
{
    public class Categoria
    {
        public Guid Id { get; set; }
        public CategoriaLibro Codigo { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public List<Libro> Libros { get; set; } = new List<Libro>();
    
    }// fn Categoria
}// fn namespace
