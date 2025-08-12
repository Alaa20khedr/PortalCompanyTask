using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interfaces
{
    public interface IGenericRepository<T> where T : class, new()
    {
        Task<T> GetByIdAsync(int id);
        Task<T> GetByIdAsync<TKey>(TKey id);
        Task<IReadOnlyList<T>> FindAsync(
            Expression<Func<T, bool>> predicate,
            Func<IQueryable<T>, IQueryable<T>> include = null);
        Task<IEnumerable<T>> GetAllAsync(bool trackChanges = false);
        Task AddAsync(T entity);
        Task AddAllAsync(IEnumerable<T> entities);
        void Update(T entity);
        void Delete(T entity);
        void DeleteAll(IEnumerable<T> entities);
        Task<IEnumerable<TResult>> GetProjectionAsync<TResult>(
        Expression<Func<T, TResult>> selector,
        Expression<Func<T, bool>> filter = null,
        Func<IQueryable<T>, IQueryable<T>> include = null,
        bool trackChanges = false,
        CancellationToken cancellationToken = default);

        Task<IEnumerable<TResult>> GetPagedProjectionAsync<TResult>(
        Expression<Func<T, TResult>> selector,
        Expression<Func<T, bool>> filter = null,
        Func<IQueryable<T>, IQueryable<T>> include = null,
        bool trackChanges = false,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    }
}
