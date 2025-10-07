using Microsoft.Extensions.DependencyInjection;
using OnionHomeLibrary.Contract.RepositoryInterfaces;
using OnionHomeLibrary.Persistence.RepositoryConcretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Persistence.DependencyResolvers
{
    public static class RepositoryResolver
    {
        public static void AddRepositoryService(this IServiceCollection services) 
        {
            services.AddScoped<IBookRepository,BookRepository>();
            services.AddScoped<ITagRepository,TagRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IRoomRepository, RoomRepository>();
            services.AddScoped<IShelfRepository, ShelfRepository>();    
            services.AddScoped<IBookTagRepository, BookTagRepository>();
            services.AddScoped<IAuthorRepository, AuthorRepository>();


        }
    }
}
