using Gimnasio.API.Application.Interfaces.Mappings;
using Gimnasio.API.Application.Interfaces.Persistence;
using Gimnasio.API.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Infrastructure.Repositories
{
    public class Repository<TDomain, TPersistence> : IRepository<TDomain>
    where TDomain : class
    where TPersistence : class
    {
        protected readonly GimnasioDbContext _dbContext;
        protected readonly DbSet<TPersistence> _dbSet;
        protected readonly IEntityMapper<TDomain, TPersistence> _mapper;

        public Repository(GimnasioDbContext dbContext, IEntityMapper<TDomain, TPersistence> mapper)
        {
            _dbContext = dbContext;
            _dbSet = dbContext.Set<TPersistence>();
            _mapper = mapper;
        }

        public IQueryable<TDomain> Query()
        {
            return _dbSet
                .AsEnumerable()
                .Select(_mapper.ToDomain)
                .AsQueryable();
        }

        public async Task<TDomain?> GetByIdAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);

            return entity is null
                ? null
                : _mapper.ToDomain(entity);
        }

        public async Task AddAsync(TDomain entity)
        {
            var persistence = _mapper.ToPersistence(entity);

            await _dbSet.AddAsync(persistence);
        }

        public void Update(TDomain entity)
        {
            var persistence = _mapper.ToPersistence(entity);

            _dbSet.Update(persistence);
        }

        public async Task<bool> Remove(int id)
        {
            var entity = await _dbSet.FindAsync(id);

            if (entity is null)
                return false;

            _dbSet.Remove(entity);

            return true;
        }
    }
}
