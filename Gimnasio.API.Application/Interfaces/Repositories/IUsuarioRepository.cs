using Gimnasio.API.Application.Interfaces.Persistence;
using Gimnasio.API.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Application.Interfaces.Repositories
{
    public interface IUsuarioRepository : IRepository<UsuarioEntity>
    {
        Task<UsuarioEntity?> ObtenerPorIdAsync(int usuarioId, int gimnasioId);

        Task<IEnumerable<UsuarioEntity>> ObtenerTodosAsync(int gimnasioId);

        Task<bool> ExisteCorreoAsync(int gimnasioId, string correo, int? usuarioIdExcluir = null);

        Task ActualizarAsync(UsuarioEntity usuario);

        Task<bool> DesactivarAsync(int usuarioId, int gimnasioId);

        Task<IEnumerable<UsuarioEntity>> BuscarAsync(int gimnasioId, string termino);
    }
}
