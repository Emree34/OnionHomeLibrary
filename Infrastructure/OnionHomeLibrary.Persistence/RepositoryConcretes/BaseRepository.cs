using Microsoft.EntityFrameworkCore;
using OnionHomeLibrary.Contract.RepositoryInterfaces;
using OnionHomeLibrary.Domain.Interfaces;
using OnionHomeLibrary.Persistence.ContextClasses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OnionHomeLibrary.Persistence.RepositoryConcretes
{
    public abstract class BaseRepository<T> : IRepository<T> where T : class, IEntity
    {
        readonly MyContext _context;
        readonly DbSet<T> _dbSet;

        public BaseRepository(MyContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }
        public async Task CreateAsync(T entity)
        {
            _context.AddAsync(entity);
            await SaveChangesAsync();

        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public Task RemoveAsync(T entity)
        {
            _dbSet.Remove(entity); 
            return SaveChangesAsync();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public IQueryable<X> Select<X>(Expression<Func<T, X>> exp) where X : class
        {
            return _dbSet.Select(exp);
        }

        public async Task UpdateAsync(T oldValue, T newValue)
        {
            _dbSet.Entry(oldValue).CurrentValues.SetValues(newValue);
            await SaveChangesAsync();
        }

        public IQueryable<T> Where(Expression<Func<T, bool>> exp)
        {
            return _dbSet.Where(exp);
        }
    }
}
