using System.Linq.Expressions;
using WebApplication2.Enteties;

namespace WebApplication2.Repos.Interfaces
{
    public interface IMemberShipRepo
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct = default);

    }
}
