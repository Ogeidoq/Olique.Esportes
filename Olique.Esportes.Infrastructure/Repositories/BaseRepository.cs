using Microsoft.EntityFrameworkCore;
using Olique.Esportes.Domain;
using Olique.Esportes.Infrastructure;
using System.Linq.Expressions;

namespace Olique.Esportes.Infrastructure
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

        public BaseRepository(IDbContextFactory<ApplicationDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task AddAsync(T entity)
        {
            await using var context = _contextFactory.CreateDbContext();
            var dbSet = context.Set<T>();
            await dbSet.AddAsync(entity);
            await context.SaveChangesAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            await using var context = _contextFactory.CreateDbContext();
            var dbSet = context.Set<T>();
            return await dbSet.FindAsync(id);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            await using var context = _contextFactory.CreateDbContext();
            var dbSet = context.Set<T>();
            return await dbSet.ToListAsync();
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            await using var context = _contextFactory.CreateDbContext();
            var dbSet = context.Set<T>();
            return await dbSet.Where(predicate).ToListAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            await using var context = _contextFactory.CreateDbContext();
            var dbSet = context.Set<T>();
            dbSet.Update(entity);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(T entity)
        {
            await using var context = _contextFactory.CreateDbContext();
            var dbSet = context.Set<T>();
            dbSet.Remove(entity);
            await context.SaveChangesAsync();
        }

        // SaveChangesAsync is kept to satisfy the interface but is not used when
        // operations save changes immediately using their own context instances.
        public Task<int> SaveChangesAsync()
        {
            return Task.FromResult(0);
        }
    }
}
