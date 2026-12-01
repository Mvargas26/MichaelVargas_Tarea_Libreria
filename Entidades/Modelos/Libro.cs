using Entidades.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Entidades.Modelos
{
    public class Libro
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "El título del libro es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El título debe tener entre 3 y 100 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]+$", ErrorMessage = "El título solo debe contener caracteres alfanuméricos.")]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El autor es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El autor debe tener entre 3 y 100 caracteres.")]
        [RegularExpression(@"^[a-zA-Z0-9áéíóúÁÉÍÓÚñÑüÜ\s]+$", ErrorMessage = "El autor solo debe contener caracteres alfanuméricos.")]
        public string Autor { get; set; } = string.Empty;

        [Required(ErrorMessage = "El ISBN es obligatorio.")]
        [RegularExpression(@"^(\d{10}|\d{13})$", ErrorMessage = "El ISBN debe ser una cadena numérica de exactamente 10 o 13 dígitos.")]
        public string Isbn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar el formato del libro.")]
        public FormatoLibro Formato { get; set; }

        [Range(1, 5000, ErrorMessage = "La cantidad de páginas debe estar entre 1 y 5000.")]
        public int CantidadPaginas { get; set; }

        [Required(ErrorMessage = "Debe seleccionar la categoría del libro.")]
        public CategoriaLibro Categoria { get; set; }
    }//fn Libro
}//fn namespace
