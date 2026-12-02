using Gimnasio.API.Application.DTOs.Usuarios;
using Gimnasio.API.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Gimnasio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        #region Dependencies

        private readonly IUsuarioService _usuarioService;

        public UsuarioController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        #endregion

        #region Create

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CrearUsuarioDto dto)
        {
            var resultado = await _usuarioService.CrearAsync(dto);

            return Ok(resultado);
        }

        #endregion

        #region Read

        [HttpGet("{usuarioId:int}")]
        public async Task<IActionResult> ObtenerPorId(int usuarioId, [FromQuery] int gimnasioId)
        {
            var resultado = await _usuarioService.ObtenerPorIdAsync(usuarioId, gimnasioId);

            return Ok(resultado);
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos([FromQuery] int gimnasioId)
        {
            var resultado = await _usuarioService.ObtenerTodosAsync(gimnasioId);

            return Ok(resultado);
        }

        #endregion

        #region Update

        [HttpPut]
        public async Task<IActionResult> Actualizar([FromBody] ActualizarUsuarioDto dto)
        {
            var resultado = await _usuarioService.ActualizarAsync(dto);

            return Ok(resultado);
        }

        #endregion

        #region Delete

        [HttpDelete("{usuarioId:int}")]
        public async Task<IActionResult> Eliminar(int usuarioId, [FromQuery] int gimnasioId)
        {
            var resultado = await _usuarioService.EliminarAsync(usuarioId, gimnasioId);

            return Ok(resultado);
        }

        #endregion

        #region Search

        [HttpGet("buscar")]
        public async Task<IActionResult> Buscar([FromQuery] int gimnasioId, [FromQuery] string termino)
        {
            var resultado = await _usuarioService.BuscarAsync(gimnasioId, termino);

            return Ok(resultado);
        }

        [HttpGet("existe-correo")]
        public async Task<IActionResult> ExisteCorreo([FromQuery] int gimnasioId, [FromQuery] string correo)
        {
            var resultado = await _usuarioService.ExisteCorreoAsync(gimnasioId, correo);

            return Ok(resultado);
        }

        #endregion
    }

}
