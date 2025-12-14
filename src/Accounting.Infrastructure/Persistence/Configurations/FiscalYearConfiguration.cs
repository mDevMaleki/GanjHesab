using Accounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Infrastructure.Persistence.Configurations;

public class FiscalYearConfiguration : IEntityTypeConfiguration<FiscalYear>
{
    public void Configure(EntityTypeBuilder<FiscalYear> builder)
    {
        builder.ToTable("FiscalYears");

        builder.HasKey(fy => fy.Id);

        builder.Property(fy => fy.Title)
            .IsRequired()
            .HasMaxLength(256);

        builder.Property(fy => fy.StartDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(fy => fy.EndDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(fy => fy.IsClosed)
            .IsRequired();
    }
}
