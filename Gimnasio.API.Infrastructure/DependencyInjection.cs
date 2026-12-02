using Gimnasio.API.Application.Interfaces.Mappings;
using Gimnasio.API.Application.Interfaces.Persistence;
using Gimnasio.API.Application.Interfaces.Repositories;
using Gimnasio.API.Domain.Entities;
using Gimnasio.API.Infrastructure.Mappers;
using Gimnasio.API.Infrastructure.Persistence.Context;
using Gimnasio.API.Infrastructure.Persistence.Models;
using Gimnasio.API.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gimnasio.API.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<GimnasioDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("GimnasioConnection")));

            services.AddScoped<IUnitOfWork, UnitOfWork.UnitOfWork>();
            services.AddScoped<IRepositoryFactory, RepositoryFactory>();
            
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();            
            services.AddScoped<IEntityMapper<UsuarioEntity, Usuario>, UsuarioMapper>();

            return services;
        }
    }
}
