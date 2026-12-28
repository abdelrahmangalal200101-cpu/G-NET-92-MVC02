using System.Linq.Expressions;
using WebApplication2.Enteties;

namespace WebApplication2.Repos.Interfaces
{
    public interface IMemberRepository : IGenericRepo<Member>
    {
        Task<Member> GetMemberWithCurrentorUpcomingMemberShips(int memberId , CancellationToken ct = default);

    }
}
