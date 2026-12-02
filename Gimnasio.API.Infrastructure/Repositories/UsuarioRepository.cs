using Gimnasio.API.Application.Interfaces.Mappings;
using Gimnasio.API.Application.Interfaces.Repositories;
using Gimnasio.API.Domain.Entities;
using Gimnasio.API.Infrastructure.Mappers;
using Gimnasio.API.Infrastructure.Persistence.Context;
using Gimnasio.API.Infrastructure.Persistence.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Infrastructure.Repositories
{
    public class UsuarioRepository : Repository<UsuarioEntity, Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(GimnasioDbContext context, IEntityMapper<UsuarioEntity, Usuario> mapper)
            : base(context, mapper)
        {
        }

        #region Queries

        public async Task<UsuarioEntity?> ObtenerPorIdAsync(int usuarioId, int gimnasioId)
        {
            var usuario = await _dbContext.Usuarios
                .AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.UsuarioId == usuarioId &&
                    u.GimnasioId == gimnasioId &&
                    u.Activo);

            return usuario == null ? null : _mapper.ToDomain(usuario);
        }

        public async Task<IEnumerable<UsuarioEntity>> ObtenerTodosAsync(int gimnasioId)
        {
            var usuarios = await _dbContext.Usuarios
                .AsNoTracking()
                .Where(u => u.GimnasioId == gimnasioId && u.Activo)
                .OrderBy(u => u.Nombre)
                .ToListAsync();

            return usuarios.Select(u => _mapper.ToDomain(u));
        }

        public async Task<bool> ExisteCorreoAsync(int gimnasioId, string correo, int? usuarioIdExcluir = null)
        {
            return await _dbContext.Usuarios.AnyAsync(u =>
                u.GimnasioId == gimnasioId &&
                u.Correo == correo &&
                u.Activo &&
                (!usuarioIdExcluir.HasValue || u.UsuarioId != usuarioIdExcluir.Value));
        }

        public async Task<IEnumerable<UsuarioEntity>> BuscarAsync(int gimnasioId, string termino)
        {
            termino = termino.Trim();

            var usuarios = await _dbContext.Usuarios
                .AsNoTracking()
                .Where(u =>
                    u.GimnasioId == gimnasioId &&
                    u.Activo &&
                    (
                        u.Nombre.Contains(termino) ||
                        u.ApellidoPaterno.Contains(termino) ||
                        (u.ApellidoMaterno != null && u.ApellidoMaterno.Contains(termino)) ||
                        u.Correo.Contains(termino) ||
                        (u.Telefono != null && u.Telefono.Contains(termino))
                    ))
                .OrderBy(u => u.Nombre)
                .ToListAsync();

            return usuarios.Select(u => _mapper.ToDomain(u));
        }

        #endregion

        #region Update

        public async Task ActualizarAsync(UsuarioEntity usuario)
        {
            var usuarioExistente = await _dbContext.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.UsuarioId == usuario.UsuarioId &&
                    u.GimnasioId == usuario.GimnasioId &&
                    u.Activo);

            if (usuarioExistente == null)
                throw new KeyNotFoundException("El usuario no existe.");

            usuarioExistente.Nombre = usuario.Nombre;
            usuarioExistente.ApellidoPaterno = usuario.ApellidoPaterno;
            usuarioExistente.ApellidoMaterno = usuario.ApellidoMaterno;
            usuarioExistente.Correo = usuario.Correo;
            usuarioExistente.Telefono = usuario.Telefono;
            usuarioExistente.TipoAutenticacion = usuario.TipoAutenticacion;
            usuarioExistente.FechaActualizacion = DateTime.UtcNow;
        }

        #endregion

        #region Delete

        public async Task<bool> DesactivarAsync(int usuarioId, int gimnasioId)
        {
            var usuario = await _dbContext.Usuarios
                .FirstOrDefaultAsync(u =>
                    u.UsuarioId == usuarioId &&
                    u.GimnasioId == gimnasioId &&
                    u.Activo);

            if (usuario == null)
                return false;

            usuario.Activo = false;
            usuario.FechaActualizacion = DateTime.UtcNow;

            return true;
        }

        #endregion
    }
}
