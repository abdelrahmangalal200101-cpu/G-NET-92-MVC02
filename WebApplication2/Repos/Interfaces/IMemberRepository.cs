using System.Linq.Expressions;
using WebApplication2.Enteties;

namespace WebApplication2.Repos.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct = default);

        Task<Member?> GetFirstOrDefualt(Expression<Func<Member, bool>> condition , bool tracking = false, CancellationToken ct = default);

        Task<Member> GetMemberWithCurrentorUpcomingMemberShips(int memberId , CancellationToken ct = default);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate , CancellationToken ct = default);

        Task<int> AddMember(Member member , CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct = default);

        Task<int> DeleteMemberAsync (Member entity , CancellationToken ct = default);


    }
}
