using Gimnasio.API.Application.Interfaces.Persistence;
using Gimnasio.API.Application.Interfaces.Repositories;
using Gimnasio.API.Infrastructure.Persistence.Context;
using Gimnasio.API.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Infrastructure.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GimnasioDbContext _context;
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IServiceProvider _serviceProvider;

        private readonly Dictionary<Type, object> _repositories = new();

        public UnitOfWork(GimnasioDbContext context, IRepositoryFactory repositoryFactory, IServiceProvider serviceProvider)
        {
            _context = context;
            _repositoryFactory = repositoryFactory;
            _serviceProvider = serviceProvider;
        }

        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T);

            if (!_repositories.TryGetValue(type, out var repository))
            {
                repository = _repositoryFactory.Create<T>();
                _repositories.Add(type, repository);
            }

            return (IRepository<T>)repository;
        }

        public TRepository GetRepository<TRepository>()
            where TRepository : class
        {
            return _serviceProvider.GetRequiredService<TRepository>();
        }

        public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
    }
}
