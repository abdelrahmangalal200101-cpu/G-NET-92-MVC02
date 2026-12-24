namespace WebApplication2.ViewModels.Members
{
    public class MembersDetailsViewModel : MemberViewModel
    {
            public string DateOfBirth { get; set; } = default!;
            public string Address { get; set; } = default!;

            public string? PlanName { get; set; }
            public string? MembershipStatus { get; set; }
            public string? MembershipStartDate { get; set; }
            public string? MembershipEndDate { get; set; }
        
    }
}
