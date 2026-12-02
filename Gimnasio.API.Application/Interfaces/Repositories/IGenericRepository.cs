using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Application.Interfaces.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> ObtenerPorIdAsync(int id);

        Task<IEnumerable<T>> ObtenerTodosAsync();

        Task AgregarAsync(T entidad);

        void Actualizar(T entidad);

        void Eliminar(T entidad);

        Task<bool> ExisteAsync(int id);
    }
}
