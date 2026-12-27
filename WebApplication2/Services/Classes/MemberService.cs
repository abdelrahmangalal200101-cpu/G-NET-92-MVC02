using AutoMapper;
using WebApplication2.Enteties;
using WebApplication2.Repos.Interfaces;
using WebApplication2.Services.Interfaces;
using WebApplication2.ViewModels.Members;

namespace WebApplication2.Services.Classes
{
    public class MemberService : IMemberService 
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMemberShipRepo _memberShipRepo;

        public MemberService(IMemberRepository memberRepository , IMapper mapper , IMemberShipRepo memberShipRepo)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _memberShipRepo = memberShipRepo;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - model.DateOfBirth.Year;
            if (model.DateOfBirth > today.AddYears(-age)) age--;

            if (age < 16)
                return false;

            var isDuplicate = await _memberRepository.AnyAsync(
                m => m.Email == model.Email || m.Phone == model.Phone, ct);

            if (isDuplicate)
                return false;

            var member = _mapper.Map<Member>(model);
            var affectedRows = await _memberRepository.AddMember(member, ct);

            return affectedRows > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefualt(m => m.Id == id, true , ct: ct);

            if(await _memberShipRepo.AnyAsync(mb => mb.MemberId == id && mb.EndDate > DateTime.Now , ct))
            {
                return false;
            }

            return await _memberRepository.DeleteMemberAsync(member, ct) > 0;
        }

        public async Task<MembersDetailsViewModel?> GetMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetMemberWithCurrentorUpcomingMemberShips(memberId, ct);

            if (member is null)
                return null;

            var memberViewModel = _mapper.Map<MembersDetailsViewModel>(member);

            var activeMembership = member.MemberShips.FirstOrDefault();

            if(activeMembership is not null)
            {
                memberViewModel.MembershipStatus = activeMembership.StartDate > DateTime.UtcNow
            ? "Upcoming"
            : "Active";
            }

            return memberViewModel;
        }

        public async Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetMembersAsync(ct);

            var memberViewModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);

            return memberViewModels;
        }

        public async Task<UpdateMemberViewModel> GetMemberToUpdate(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefualt(m => m.Id == memberId , ct : ct);

            var memberUpdateViewModel = _mapper.Map<UpdateMemberViewModel>(member);

            return memberUpdateViewModel;


        }

        public async Task<bool> UpdateMember(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.GetFirstOrDefualt(m => m.Id == id , true , ct);

            if (member == null)
            {
                return false;
            }

            var isDuplicate = await _memberRepository.AnyAsync(
                 m => m.Id != id && m.Email == model.Email || m.Phone == model.Phone);

            if (isDuplicate)
                return false;

            _mapper.Map(model, member);

            return await _memberRepository.UpdateAsync(ct) > 0;

        }
    }
}
