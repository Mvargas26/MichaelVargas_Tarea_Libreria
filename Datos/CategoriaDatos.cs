using Entidades.Enums;
using Entidades.Modelos;
using System;
using System.Collections.Generic;
using System.Text;

namespace Datos
{

    public class CategoriaDatos
    {
        private readonly List<Categoria> _categorias;

        public CategoriaDatos()
        {
            _categorias = new List<Categoria>();
            AgregarCategoriasEjemplo();
        }

        public List<Categoria> ObtenerTodas()
        {
            return _categorias;
        }// fin ObtenerTodas

        #region MetodosInternos

        private void AgregarCategoriasEjemplo()
        {
            _categorias.Add(new Categoria
            {
                Id = Guid.NewGuid(),
                Codigo = CategoriaLibro.LiteraturaYFiccion,
                Nombre = "Literatura y ficción",
                Descripcion = "Novelas, cuentos y poesía."
            });

            _categorias.Add(new Categoria
            {
                Id = Guid.NewGuid(),
                Codigo = CategoriaLibro.CienciaYTecnologia,
                Nombre = "Ciencia y tecnología",
                Descripcion = "Programación, redes y bases de datos."
            });

            _categorias.Add(new Categoria
            {
                Id = Guid.NewGuid(),
                Codigo = CategoriaLibro.HistoriaYSociedad,
                Nombre = "Historia y sociedad",
                Descripcion = "Historia, biografías y ciencias sociales."
            });
        }// fin AgregarCategoriasEjemplo

        #endregion
    }

}// fn namespace
