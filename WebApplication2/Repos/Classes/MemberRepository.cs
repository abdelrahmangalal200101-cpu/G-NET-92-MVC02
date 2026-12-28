using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Repos.Classes
{
    public class MemberRepository : GenericRepo<Member> , IMemberRepository
    {
        private readonly GymDbContext _gymDbContext;

        public MemberRepository(GymDbContext gymDbContext) : base(gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }


        public async Task<Member?> GetMemberWithCurrentorUpcomingMemberShips(int memberId, CancellationToken ct = default)
        {
            var Member = await _gymDbContext.Members.AsNoTracking().Include(m => m.MemberShips.Where(mp => mp.EndDate > DateTime.UtcNow).OrderBy(mp => mp.StartDate).Take(1)).
                ThenInclude(mp => mp.Plan).FirstOrDefaultAsync(m => m.Id == memberId , ct);

            return Member;
        }


    }
}
