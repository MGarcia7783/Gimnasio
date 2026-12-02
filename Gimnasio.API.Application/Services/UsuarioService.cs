using Gimnasio.API.Application.DTOs.Usuarios;
using Gimnasio.API.Application.Interfaces.Persistence;
using Gimnasio.API.Application.Interfaces.Repositories;
using Gimnasio.API.Application.Interfaces.Services;
using Gimnasio.API.Application.Response;
using Gimnasio.API.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Application.Services
{
    public class UsuarioService : IUsuarioService
    {
        #region Dependencies

        private readonly IUnitOfWork _unitOfWork;

        public UsuarioService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #endregion

        #region Create

        public async Task<ResponseViewModel<bool>> CrearAsync(CrearUsuarioDto dto)
        {
            try
            {
                var usuarioRepository = _unitOfWork.GetRepository<IUsuarioRepository>();

                // Verificar correo duplicado.
                if (await usuarioRepository.ExisteCorreoAsync(dto.GimnasioId, dto.Correo))
                    return ResponseHelper.CrearRespuestaError<bool>("El correo electrónico ya está registrado.", 409);

                // Construir entidad de dominio.
                var usuario = new UsuarioEntity(
                    dto.Nombre,
                    dto.ApellidoPaterno,
                    dto.Correo,
                    dto.GimnasioId,
                    dto.TipoAutenticacion)
                {
                    ApellidoMaterno = dto.ApellidoMaterno,
                    Telefono = dto.Telefono
                };

                // Registrar usuario.
                await usuarioRepository.AddAsync(usuario);

                await _unitOfWork.SaveChangesAsync();

                return ResponseHelper.CrearRespuestaExito(true, "Usuario registrado exitosamente.");
            }
            catch (Exception ex)
            {
                return ResponseHelper.CrearRespuestaError<bool>("Ocurrió un error al registrar el usuario. Por favor, intente nuevamente.", 500);
            }
        }

        #endregion

        #region Read

        public async Task<ResponseViewModel<UsuarioDto>> ObtenerPorIdAsync(int usuarioId, int gimnasioId)
        {
            try
            {
                var usuarioRepository = _unitOfWork.GetRepository<IUsuarioRepository>();

                var usuario = await usuarioRepository.ObtenerPorIdAsync(usuarioId, gimnasioId);

                if (usuario == null)
                    return ResponseHelper.CrearRespuestaError<UsuarioDto>("No se encontró el usuario solicitado.", 404);

                return ResponseHelper.CrearRespuestaExito(MapearUsuario(usuario), "Usuario obtenido exitosamente.");
            }
            catch (Exception ex)
            {
                return ResponseHelper.CrearRespuestaError<UsuarioDto>("Ocurrió un error al obtener el usuario. Por favor, intente nuevamente.", 500);
            }
        }

        public async Task<ResponseViewModel<IEnumerable<UsuarioDto>>> ObtenerTodosAsync(int gimnasioId)
        {
            try
            {
                var usuarioRepository = _unitOfWork.GetRepository<IUsuarioRepository>();

                var usuarios = await usuarioRepository.ObtenerTodosAsync(gimnasioId);

                var resultado = usuarios.Select(MapearUsuario).ToList();

                return ResponseHelper.CrearRespuestaExito<IEnumerable<UsuarioDto>>(resultado, 
                    resultado.Count > 0 ? "Usuarios encontrados exitosamente." : "No se encontraron usuarios.");
            }
            catch (Exception ex)
            {
                return ResponseHelper.CrearRespuestaError<IEnumerable<UsuarioDto>>("Ocurrió un error al obtener los usuarios. Por favor, intente nuevamente.", 500);
            }
        }

        #endregion

        #region Update

        public async Task<ResponseViewModel<bool>> ActualizarAsync(ActualizarUsuarioDto dto)
        {
            try
            {
                var usuarioRepository = _unitOfWork.GetRepository<IUsuarioRepository>();

                // Verificar existencia.
                var usuarioExistente = await usuarioRepository.ObtenerPorIdAsync(dto.UsuarioId, dto.GimnasioId);

                if (usuarioExistente == null)
                    return ResponseHelper.CrearRespuestaError<bool>("No se encontró el usuario que desea actualizar.", 404);

                // Verificar correo duplicado.
                if (await usuarioRepository.ExisteCorreoAsync(dto.GimnasioId, dto.Correo, dto.UsuarioId))
                    return ResponseHelper.CrearRespuestaError<bool>("El correo electrónico ya pertenece a otro usuario.", 409);

                // Construir entidad actualizada.
                var usuario = new UsuarioEntity(
                    dto.Nombre,
                    dto.ApellidoPaterno,
                    dto.Correo,
                    dto.GimnasioId,
                    dto.TipoAutenticacion)
                {
                    UsuarioId = dto.UsuarioId,
                    ApellidoMaterno = dto.ApellidoMaterno,
                    Telefono = dto.Telefono
                };

                await usuarioRepository.ActualizarAsync(usuario);

                await _unitOfWork.SaveChangesAsync();

                return ResponseHelper.CrearRespuestaExito(true, "Usuario actualizado exitosamente.");
            }
            catch (Exception ex)
            {
                return ResponseHelper.CrearRespuestaError<bool>("Ocurrió un error al actualizar el usuario. Por favor, intente nuevamente.", 500);
            }
        }

        #endregion

        #region Delete

        public async Task<ResponseViewModel<bool>> EliminarAsync(int usuarioId, int gimnasioId)
        {
            try
            {
                var usuarioRepository = _unitOfWork.GetRepository<IUsuarioRepository>();

                var eliminado = await usuarioRepository.DesactivarAsync(usuarioId, gimnasioId);

                if (!eliminado)
                    return ResponseHelper.CrearRespuestaError<bool>("No se encontró el usuario que desea eliminar.", 404);

                await _unitOfWork.SaveChangesAsync();

                return ResponseHelper.CrearRespuestaExito(true, "Usuario eliminado exitosamente.");
            }
            catch (Exception ex)
            {
                return ResponseHelper.CrearRespuestaError<bool>("Ocurrió un error al eliminar el usuario. Por favor, intente nuevamente.", 500);
            }
        }

        #endregion

        #region Search

        public async Task<ResponseViewModel<IEnumerable<UsuarioDto>>> BuscarAsync(int gimnasioId, string termino)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(termino))
                    return ResponseHelper.CrearRespuestaError<IEnumerable<UsuarioDto>>("Debe proporcionar un término de búsqueda.", 400);

                var usuarioRepository = _unitOfWork.GetRepository<IUsuarioRepository>();

                var usuarios = await usuarioRepository.BuscarAsync(gimnasioId, termino);

                var resultado = usuarios.Select(MapearUsuario).ToList();              

                return ResponseHelper.CrearRespuestaExito<IEnumerable<UsuarioDto>>(resultado,
                    resultado.Count > 0 ? "Usuarios encontrados exitosamente." : "No se encontraron usuarios.");
            }
            catch (Exception ex)
            {
                return ResponseHelper.CrearRespuestaError<IEnumerable<UsuarioDto>>("Ocurrió un error al buscar usuarios. Por favor, intente nuevamente.", 500);
            }
        }

        public async Task<ResponseViewModel<bool>> ExisteCorreoAsync(int gimnasioId, string correo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(correo))
                    return ResponseHelper.CrearRespuestaError<bool>("Debe proporcionar un correo electrónico.", 400);

                var usuarioRepository = _unitOfWork.GetRepository<IUsuarioRepository>();

                var existe = await usuarioRepository.ExisteCorreoAsync(gimnasioId, correo);

                return ResponseHelper.CrearRespuestaExito(
                    existe,
                    existe ? "El correo electrónico ya está registrado." : "El correo electrónico está disponible.");
            }
            catch (Exception ex)
            {
                return ResponseHelper.CrearRespuestaError<bool>("Ocurrió un error al verificar el correo electrónico. Por favor, intente nuevamente.", 500);
            }
        }

        #endregion

        #region Private Methods

        private static UsuarioDto MapearUsuario(UsuarioEntity usuario)
        {
            return new UsuarioDto
            {
                UsuarioId = usuario.UsuarioId,
                GimnasioId = usuario.GimnasioId,
                Nombre = usuario.Nombre,
                ApellidoPaterno = usuario.ApellidoPaterno,
                ApellidoMaterno = usuario.ApellidoMaterno,
                Correo = usuario.Correo,
                Telefono = usuario.Telefono,
                TipoAutenticacion = usuario.TipoAutenticacion,
                Activo = usuario.Activo,
                FechaCreacion = usuario.FechaCreacion,
                FechaActualizacion = usuario.FechaActualizacion
            };
        }

        #endregion
    }
}
