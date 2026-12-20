using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System.Linq.Expressions;
using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Repos.Classes
{
    public class MemberShipRepo : IMemberShipRepo
    {
        private readonly GymDbContext _context;

        public MemberShipRepo(GymDbContext context)
        {
            _context = context;
        }
        public async Task<bool> AnyAsync(Expression<Func<MemberShip, bool>> condition, CancellationToken ct = default)
        {
            var membership = await _context.MemberShips.AnyAsync(condition, ct);
            return membership;
        }
    }
}
