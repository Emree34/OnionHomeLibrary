using Microsoft.Extensions.DependencyInjection;
using OnionHomeLibrary.Application.ManagerInterfaces;
using OnionHomeLibrary.InnerInfrastructure.ManagerConretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.InnerInfrastructure.DependencyResolvers
{
    public static class ManagerResolver
    {
        public static void AddManagerService(this IServiceCollection services)
        {
            services.AddScoped<IAuthorManager, AuthorManager>();
            services.AddScoped<ITagManager, TagManager>();
            services.AddScoped<ICategoryManager, CategoryManager>();
            services.AddScoped<IBookTagManager, BookTagManager>();
            services.AddScoped<IBookManager, BookManager>();
            services.AddScoped<IRoomManager, RoomManager>();
            services.AddScoped<IShelfManager, ShelfManager>();
        }
    }
}
