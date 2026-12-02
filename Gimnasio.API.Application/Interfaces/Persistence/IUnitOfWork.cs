using Gimnasio.API.Application.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Application.Interfaces.Persistence
{
    public interface IUnitOfWork
    {
        IRepository<T> Repository<T>() where T : class;

        TRepository GetRepository<TRepository>() where TRepository : class;

        Task<int> SaveChangesAsync();
    }
}
