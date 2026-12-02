using Gimnasio.API.Application.DTOs.Usuarios;
using Gimnasio.API.Application.Response;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Application.Interfaces.Services
{
    public interface IUsuarioService
    {
        Task<ResponseViewModel<bool>> CrearAsync(CrearUsuarioDto dto);

        Task<ResponseViewModel<UsuarioDto>> ObtenerPorIdAsync(int usuarioId, int gimnasioId);

        Task<ResponseViewModel<IEnumerable<UsuarioDto>>> ObtenerTodosAsync(int gimnasioId);

        Task<ResponseViewModel<bool>> ActualizarAsync(ActualizarUsuarioDto dto);

        Task<ResponseViewModel<bool>> EliminarAsync(int usuarioId, int gimnasioId);

        Task<ResponseViewModel<IEnumerable<UsuarioDto>>> BuscarAsync(int gimnasioId, string termino);

        Task<ResponseViewModel<bool>> ExisteCorreoAsync(int gimnasioId, string correo);
    }
}
