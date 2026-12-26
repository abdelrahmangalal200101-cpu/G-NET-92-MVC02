using WebApplication2.ViewModels.Members;

namespace WebApplication2.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default);

        Task<MembersDetailsViewModel> GetMemberAsync(int memberId , CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

    }
}
