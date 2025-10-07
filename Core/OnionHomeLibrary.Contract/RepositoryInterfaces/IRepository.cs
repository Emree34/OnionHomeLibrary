using OnionHomeLibrary.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Contract.RepositoryInterfaces
{
    public interface IRepository<T> where T : class, IEntity
    {
        //Queries
        Task<List<T>> GetAllAsync();
        Task<T> GetByIdAsync(int id);
        IQueryable<T> Where(Expression<Func<T, bool>> exp);
        IQueryable<X> Select<X>(Expression<Func<T, X>> exp) where X : class;


        //Func<T, bool>

        //db.Products.Where(x => x.UnitPrice < 20)

        //db.Products.Select(x => new ProductResponseModel)



        //Commands
        Task CreateAsync(T entity);
        Task UpdateAsync(T oldValue,T newValue);
        Task RemoveAsync(T entity);
        Task SaveChangesAsync();
    }
}
