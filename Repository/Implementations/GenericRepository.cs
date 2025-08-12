using Data;
using Microsoft.EntityFrameworkCore;
using Repository.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Implementations
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class, new()
    {
        private readonly ApplicationDbContext _context;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAllAsync(IEnumerable<T> entities)
            => await _context.Set<T>().AddRangeAsync(entities);

        public async Task AddAsync(T entity)
            => await _context.Set<T>().AddAsync(entity);

        public void Update(T entity)
           => _context.Set<T>().Update(entity);

        public void Delete(T entity)
            => _context.Set<T>().Remove(entity);

        public void DeleteAll(IEnumerable<T> entities)
            => _context.Set<T>().RemoveRange(entities);

        public async Task<IEnumerable<T>> GetAllAsync(bool trackChanges = false)
            => trackChanges ?
                await _context.Set<T>().AsTracking().ToListAsync() : 
                await _context.Set<T>().AsNoTracking().ToListAsync();

        public async Task<T> GetByIdAsync(int id)
            =>  await _context.Set<T>().FindAsync(id);

        public async Task<T> GetByIdAsync<TKey>(TKey id)
            => await _context.Set<T>().FindAsync(id);
        public async Task<IReadOnlyList<T>> FindAsync(
            Expression<Func<T, bool>> predicate,
            Func<IQueryable<T>, IQueryable<T>> include = null)
        {
            var query = _context.Set<T>().AsQueryable();

            if (include != null)
            {
                query = include(query);
            }

            return await query.Where(predicate).ToListAsync();
        }

        public async Task<IEnumerable<TResult>> GetProjectionAsync<TResult>(
        Expression<Func<T, TResult>> selector,
        Expression<Func<T, bool>> filter = null,
        Func<IQueryable<T>, IQueryable<T>> include = null,
        bool trackChanges = false,
        CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _context.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }
            if (trackChanges)
            {
                query = query.AsNoTracking();
            }

            return await query.Select(selector).ToListAsync(cancellationToken);
        }


        public async Task<IEnumerable<TResult>> GetPagedProjectionAsync<TResult>(
    Expression<Func<T, TResult>> selector,
    Expression<Func<T, bool>> filter = null,
    Func<IQueryable<T>, IQueryable<T>> include = null,
    bool trackChanges = false,
    int pageNumber = 1,
    int pageSize = 10,
    CancellationToken cancellationToken = default)
        {
            if (pageNumber <= 0) throw new ArgumentOutOfRangeException(nameof(pageNumber));
            if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));

            IQueryable<T> query = _context.Set<T>();

            if (include != null)
            {
                query = include(query);
            }

            if (filter != null)
            {
                query = query.Where(filter);
            }

            if (!trackChanges)
            {
                query = query.AsNoTracking();
            }

            query = query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            return await query.Select(selector).ToListAsync(cancellationToken);
        }
    }
}
