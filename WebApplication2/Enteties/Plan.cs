using System.ComponentModel.DataAnnotations;

namespace WebApplication2.Enteties
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [Range(1,365 , ErrorMessage = "Duration Must Be Between 1 , 365")]
        public int DurationDays { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }

        public ICollection<MemberShip>? PlanMembers { get; set; } = new HashSet<MemberShip>();
    }
}
