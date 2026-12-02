using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Application.Interfaces.Mappings
{
    public interface IEntityMapper<TDomain, TPersistence>
    where TDomain : class
    where TPersistence : class
    {
        TPersistence ToPersistence(TDomain entity);

        TDomain ToDomain(TPersistence entity);
    }
}
