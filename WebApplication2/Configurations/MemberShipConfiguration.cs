using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WebApplication2.Enteties;

namespace WebApplication2.Configurations
{
    public class MemberShipConfiguration : IEntityTypeConfiguration<MemberShip>
    {
        public void Configure(EntityTypeBuilder<MemberShip> builder)
        {
            builder.Property(x => x.CreatedAt)
                   .HasColumnName("StartDate")
                   .HasDefaultValueSql("GETDATE()");

            builder.HasKey(x => x.Id);

            builder.HasOne(x => x.Member)
               .WithMany(x => x.MemberShips)
               .HasForeignKey(x => x.MemberId);

            builder.HasOne(x => x.Plan)
                   .WithMany(x => x.PlanMembers)
                   .HasForeignKey(x => x.PlanId);
        }
    }
}
