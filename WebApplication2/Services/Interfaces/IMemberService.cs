using WebApplication2.ViewModels.Members;

namespace WebApplication2.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetMembersAsync(CancellationToken ct = default);

        Task<MembersDetailsViewModel> GetMemberAsync(int memberId , CancellationToken ct = default);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);

        Task<UpdateMemberViewModel> GetMemberToUpdate(int memberId, CancellationToken ct = default);

        Task<bool> UpdateMember(int id ,UpdateMemberViewModel model, CancellationToken ct = default);

        Task<bool> DeleteMemberAsync(int id , CancellationToken ct = default);

    }
}
