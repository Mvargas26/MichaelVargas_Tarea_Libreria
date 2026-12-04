using Entidades.Enums;
using Entidades.Modelos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Negocios.CategoriasNegocios;

namespace MichaelVargas_Tarea_Libreria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaNegocios _categoriaNegocios;

        public CategoriasController(ICategoriaNegocios categoriaNegocios)
        {
            _categoriaNegocios = categoriaNegocios;
        }

        [HttpGet("ObtenerListaCompleta")]
        public ActionResult<List<Categoria>> ObtenerListaCompleta()
        {
            try
            {
                List<Categoria> categorias = _categoriaNegocios.ObtenerTodas();
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//fn ObtenerListaCompleta

        [HttpGet("Detalles/{codigoCategoria}")]
        public ActionResult<Categoria> Detalles(CategoriaLibro codigoCategoria)
        {
            try
            {
                Categoria? categoria = _categoriaNegocios.ObtenerPorCodigo(codigoCategoria);
                if (categoria is null)
                {
                    return NotFound("No se encontró la categoría especificada.");
                }

                return Ok(categoria);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//fn Detalles

        [HttpGet("ObtenerLibrosPorCategoria/{codigoCategoria}")]
        public ActionResult<List<Libro>> ObtenerLibrosPorCategoria(CategoriaLibro codigoCategoria)
        {
            try
            {
                List<Libro> libros = _categoriaNegocios.ObtenerLibrosPorCategoria(codigoCategoria);
                return Ok(libros);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//fn ObtenerLibrosPorCategoria
    
    }//fn class
}//fn namespace
