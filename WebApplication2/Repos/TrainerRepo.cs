using Microsoft.EntityFrameworkCore;
using WebApplication2.Contexts;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;

namespace WebApplication2.Repos.Classes
{
    public class TrainerRepo : ITrainerRepo
    {
        private readonly GymDbContext _context;
        public TrainerRepo(GymDbContext context) => _context = context;

        public async Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default)
            => await _context.Trainers.AsNoTracking().ToListAsync(ct);

        public Task<bool> ExistsAsync(string email, string phone, CancellationToken ct = default)
            => _context.Trainers.AnyAsync(t => t.Email == email || t.Phone == phone, ct);

        public async Task<int> AddAsync(Trainer trainer, CancellationToken ct = default)
        {
            _context.Trainers.Add(trainer);
            return await _context.SaveChangesAsync(ct);
        }
    }
}