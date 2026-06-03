using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cashflow.db.Configurations;

public class OperationConfiguration : IEntityTypeConfiguration<Operation>
{
    public void Configure(EntityTypeBuilder<Operation> builder)
    {
        builder.ToTable("Operations");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
               .ValueGeneratedOnAdd();

        builder.Property(x => x.ExternalId)
               .HasMaxLength(100);

        builder.Property(x => x.OperationType)
               .IsRequired();

        builder.Property(x => x.Description)
               .HasMaxLength(500);

        builder.Property(x => x.OperationDate)
               .IsRequired();

        builder.Property(x => x.Value)
               .HasPrecision(18, 2)
               .IsRequired();

        builder.Property(x => x.CreatedAt)
               .IsRequired();

        builder.Property(x => x.UpdatedAt);

        builder.Property(x => x.DeletedAt);

        builder.HasOne(x => x.User)
               .WithMany(x => x.Operations)
               .HasForeignKey(x => x.UserId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.FinancialInstitution)
               .WithMany(x => x.Operations)
               .HasForeignKey(x => x.FinancialInstitutionId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}