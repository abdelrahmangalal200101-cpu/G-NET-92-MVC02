using AutoMapper.Execution;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Repos.Classes
{
    public class GenericRepo<T> : IGenericRepo<T> where T : BaseEntity
    {
        protected readonly GymDbContext _gymDbContext;
        protected readonly DbSet<T> _set;

        public GenericRepo(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
            _set = gymDbContext.Set<T>();
        }
        public async Task<int> Add(T entity, CancellationToken ct = default)
        {
            _set.Add(entity);
            return await _gymDbContext.SaveChangesAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
        {
            return await _set.AnyAsync(predicate, ct);

        }

        public async Task<int> DeleteMemberAsync(T entity, CancellationToken ct = default)
        {
            _set.Remove(entity);
            return await _gymDbContext.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
        {
            var enteties = await _set.AsNoTracking().ToListAsync();

            return enteties;
        }

        public async Task<T?> GetFirstOrDefualt(Expression<Func<T, bool>> condition, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<T> query = tracking ? _set : _set.AsNoTracking();

            return await query.FirstOrDefaultAsync(condition, ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await _gymDbContext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
