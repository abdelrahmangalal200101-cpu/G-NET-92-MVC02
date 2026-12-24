using WebApplication2.Repos.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Members;

namespace WebApplication2.Services.Classes
{
    public class MemberService : IMemberService 
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository;
        }

        public async Task<MembersDetailsViewModel?> GetMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberWithCurrentorUpcomingMemberShips(memberId, ct);

            if (member is null)
                return null;

            var activeMembership = member.MemberShips.FirstOrDefault();

            return new MembersDetailsViewModel
            {
                Id = member.Id,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Gender = member.Gender.ToString(),
                DateOfBirth = member.DateOfBirth.ToString("yyyy-MM-dd"),
                Address = member.Address.ToString() ?? string.Empty,
                PlanName = activeMembership?.Plan?.Name,
                MembershipStatus = activeMembership is null
                    ? null
                    : (activeMembership.StartDate > DateTime.UtcNow ? "Upcoming" : "Active"),
                MembershipStartDate = activeMembership?.StartDate.ToString("yyyy-MM-dd"),
                MembershipEndDate = activeMembership?.EndDate.ToString("yyyy-MM-dd")
            };
        }

        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetMembersAsync(ct);

            return members.Select(m => new MemberViewModel
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Gender = m.Gender.ToString()
            });
        }


    }
}
