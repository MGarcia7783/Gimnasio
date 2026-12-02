using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Application.Interfaces.Persistence
{
    public interface IRepository<T> where T : class
    {
        IQueryable<T> Query();

        Task<T> GetByIdAsync(int id);

        Task AddAsync(T entity);

        void Update(T entity);

        //void Remove(T entity);

        Task<bool> Remove(int id);
    }
}
