using Data;
using Microsoft.EntityFrameworkCore.Storage;
using Repository.Interfaces;
using System.Collections;


namespace Repository.Implementations
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _context;
        private  Hashtable repositories;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            this.repositories = new Hashtable();
        }

        public async Task<int> CompleteAsync() 
            => await _context.SaveChangesAsync();


        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class, new()
        {
            var type = typeof(TEntity).Name;
            if (!repositories.ContainsKey(type))
            {
                var repository = new GenericRepository<TEntity>(_context);
                repositories.Add(type, repository);
                return repository;
            }
            return repositories[type] as IGenericRepository<TEntity>;
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
            => await _context.Database.BeginTransactionAsync();

        public async Task CommitTransactionAsync(IDbContextTransaction transaction)
            => await transaction.CommitAsync();

        public async Task RollbackTransactionAsync(IDbContextTransaction transaction)
            => await transaction.RollbackAsync();

    }
}
