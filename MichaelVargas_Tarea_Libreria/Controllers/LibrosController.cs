using Entidades.Modelos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Negocios.LibrosNegocios;

namespace MichaelVargas_Tarea_Libreria.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        private readonly ILibroNegocios _libroNegocios;

        public LibrosController(ILibroNegocios libroNegocios)
        {
            _libroNegocios = libroNegocios;
        }

        [HttpGet("ObtenerListaCompleta")]
        public ActionResult<List<Libro>> ObtenerListaCompleta()
        {
            try
            {
                List<Libro> libros = _libroNegocios.ObtenerTodos();
                return Ok(libros);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//fn ObtenerListaCompleta

        [HttpGet("ObtenerPorId/{id}")]
        public ActionResult<Libro> ObtenerPorId(Guid id)
        {
            try
            {
                Libro? libro = _libroNegocios.ObtenerPorId(id);
                if (libro is null)
                {
                    return NotFound("No se encontró el libro con el identificador indicado.");
                }

                return Ok(libro);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//fn ObtenerPorId

        [HttpGet("ObtenerPorIsbn/{isbn}")]
        public ActionResult<Libro> ObtenerPorIsbn(string isbn)
        {
            try
            {
                Libro? libro = _libroNegocios.ObtenerPorIsbn(isbn);
                if (libro is null)
                {
                    return NotFound("No se encontró ningún libro con el ISBN indicado.");
                }

                return Ok(libro);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//fn ObtenerPorIsbn

        [HttpPost("Crear")]
        public ActionResult<Libro> Crear([FromBody] Libro nuevoLibro)
        {
            try
            {
                Libro libroCreado = _libroNegocios.Crear(nuevoLibro);
                return Ok(libroCreado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//fn Crear

        [HttpPut("Editar")]
        public ActionResult<Libro> Editar([FromBody] Libro libroActualizado)
        {
            try
            {
                bool actualizado = _libroNegocios.Actualizar(libroActualizado);
                if (!actualizado)
                {
                    return NotFound("No se encontró el libro que desea actualizar.");
                }

                return Ok(libroActualizado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//fn Editar

        [HttpDelete("Eliminar/{id}")]
        public ActionResult<bool> Eliminar(Guid id)
        {
            try
            {
                bool eliminado = _libroNegocios.Eliminar(id);
                if (!eliminado)
                {
                    return NotFound("No se encontró el libro que desea eliminar.");
                }

                return Ok(true);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }//fn Eliminar
    
    
    }//fn class
}//fn namespace
