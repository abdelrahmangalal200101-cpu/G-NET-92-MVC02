using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Repos.Classes
{
    public class PlanRepo : IPlanRepo
    {
        private readonly GymDbContext _context;

        public PlanRepo(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
            var plans = await _context.Plans.AsNoTracking().ToListAsync(ct);
            return plans;
        }

        public async Task<Plan> GetPlanbyId(int id, CancellationToken ct = default)
        {
            var plan = await _context.Plans.FindAsync([id], ct);
            return plan;
        }

        public async Task<int> UpdatedAsync(CancellationToken ct = default)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
    }
}
