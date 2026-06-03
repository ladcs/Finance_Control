using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cashflow.db.Configurations;

public class FinancialInstitutionConfiguration
    : IEntityTypeConfiguration<FinancialInstitution>
{
    public void Configure(
        EntityTypeBuilder<FinancialInstitution> builder)
    {
        builder.ToTable("FinancialInstitutions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
               .ValueGeneratedOnAdd();

        builder.Property(x => x.Name)
               .HasMaxLength(100)
               .IsRequired();

        builder.Property(x => x.CreatedAt)
               .IsRequired();

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.DeletedAt);

        builder.HasMany(x => x.Operations)
               .WithOne(x => x.FinancialInstitution)
               .HasForeignKey(x => x.FinancialInstitutionId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}