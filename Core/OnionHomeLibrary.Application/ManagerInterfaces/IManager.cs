using OnionHomeLibrary.Application.DTOInterfaces;
using OnionHomeLibrary.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Application.ManagerInterfaces
{
    public interface IManager<T,U> where T:class,IDto where U:class,IEntity
    {

        //Business Logic For Queries
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        //List<T> Where(Expression<Func<T, bool>> exp);
        List<T> Select(Expression<Func<U, T>> exp);
        List<T> GetActives();
        List<T> GetPassives();
        List<T> GetUpdateds();

        //Business Logic For Commands
        Task CreateAsync(T entity);
        Task UpdateAsync(T entity);
        Task<string> HardDeleteAsync(int id);
        Task SoftDeleteAsync(int id);




    }
}
