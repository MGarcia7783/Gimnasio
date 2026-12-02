using Gimnasio.API.Application.Interfaces.Mappings;
using Gimnasio.API.Application.Interfaces.Persistence;
using Gimnasio.API.Infrastructure.Persistence.Context;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Infrastructure.Repositories
{
    public class RepositoryFactory : IRepositoryFactory
    {
        private readonly GimnasioDbContext _dbContext;
        private readonly IServiceProvider _serviceProvider;

        public RepositoryFactory(GimnasioDbContext dbContext, IServiceProvider serviceProvider)
        {
            _dbContext = dbContext;
            _serviceProvider = serviceProvider;
        }

        public IRepository<T> Create<T>() where T : class
        {
            var mapperType = typeof(IEntityMapper<,>)
                .MakeGenericType(typeof(T), ObtenerTipoPersistencia(typeof(T)));

            var mapper = _serviceProvider.GetRequiredService(mapperType);

            var persistenceType = mapperType.GetGenericArguments()[1];

            var repositoryType = typeof(Repository<,>)
                .MakeGenericType(typeof(T), persistenceType);

            return (IRepository<T>)Activator.CreateInstance(
                repositoryType,
                _dbContext,
                mapper)!;
        }

        private Type ObtenerTipoPersistencia(Type domainType)
        {
            var mapperInterface = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .SelectMany(t => t.GetInterfaces())
                .FirstOrDefault(i =>
                    i.IsGenericType &&
                    i.GetGenericTypeDefinition() == typeof(IEntityMapper<,>) &&
                    i.GetGenericArguments()[0] == domainType);

            if (mapperInterface is null)
            {
                throw new InvalidOperationException(
                    $"No se encontró un mapper para {domainType.Name}.");
            }

            return mapperInterface.GetGenericArguments()[1];
        }
    }
}
