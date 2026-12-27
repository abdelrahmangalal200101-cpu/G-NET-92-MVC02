using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Repos.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _gymDbContext;

        public MemberRepository(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<int> AddMember(Member member, CancellationToken ct = default)
        {
            _gymDbContext.Members.Add(member);
            return await _gymDbContext.SaveChangesAsync();
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
        {
            return await _gymDbContext.Members.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteMemberAsync(Member entity, CancellationToken ct = default)
        {
            _gymDbContext.Members.Remove(entity);
            return await _gymDbContext.SaveChangesAsync(ct);
        }

        public async Task<Member?> GetFirstOrDefualt(Expression<Func<Member, bool>> condition, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<Member> query = tracking ? _gymDbContext.Members : _gymDbContext.Members.AsNoTracking();

            return await query.FirstOrDefaultAsync(condition, ct);
        }

        public async Task<IEnumerable<Member>> GetMembersAsync(CancellationToken ct = default)
        {
            var members = await _gymDbContext.Members.AsNoTracking().ToListAsync();

            return members;
        }

        public async Task<Member> GetMemberWithCurrentorUpcomingMemberShips(int memberId, CancellationToken ct = default)
        {
            var Member = await _gymDbContext.Members.AsNoTracking().Include(m => m.MemberShips.Where(mp => mp.EndDate > DateTime.UtcNow).OrderBy(mp => mp.StartDate).Take(1)).
                ThenInclude(mp => mp.Plan).FirstOrDefaultAsync(m => m.Id == memberId , ct);

            return Member;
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
