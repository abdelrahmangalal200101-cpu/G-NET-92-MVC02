using System.Linq.Expressions;
using WebApplication2.Enteties;

namespace WebApplication2.Repos.Interfaces
{
    public interface IGenericRepo<T> where T : BaseEntity 
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);

        Task<T?> GetFirstOrDefualt(Expression<Func<T , bool>> condition, bool tracking = false, CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

        Task<int> Add(T entity, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<int> DeleteMemberAsync(T entity, CancellationToken ct = default);
    }
}
