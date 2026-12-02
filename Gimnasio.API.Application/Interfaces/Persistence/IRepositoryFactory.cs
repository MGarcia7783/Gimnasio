using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Application.Interfaces.Persistence
{
    public interface IRepositoryFactory
    {
        IRepository<T> Create<T>() where T : class;
    }
}
