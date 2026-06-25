using G_Net_34_MVC01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace G_Net_34_MVC01.Configurations
{

    public class PlanConfigurations : IEntityTypeConfiguration<plan>
    {
        public void Configure(EntityTypeBuilder<plan> builder)
        {
            builder.Property(x => x.Name)
                .HasColumnType("varchar")
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasMaxLength(300);

            builder.Property(x=>x.Price)
                .HasPrecision (10,2);

            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");
            builder.ToTable(Tb =>
            {
                Tb.HasCheckConstraint("PlanDuratonChek", "DurationDays Between 1 and 365");
            });
        }
    }
}
