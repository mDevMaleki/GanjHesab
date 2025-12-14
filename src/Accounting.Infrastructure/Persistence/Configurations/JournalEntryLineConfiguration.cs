using Accounting.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Accounting.Infrastructure.Persistence.Configurations;

public class JournalEntryLineConfiguration : IEntityTypeConfiguration<JournalEntryLine>
{
    public void Configure(EntityTypeBuilder<JournalEntryLine> builder)
    {
        builder.ToTable("JournalEntryLines");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.JournalEntryId)
            .IsRequired();

        builder.Property(l => l.AccountId)
            .IsRequired();

        builder.Property(l => l.Description)
            .HasMaxLength(512);

        builder.Property(l => l.Debit)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(l => l.Credit)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.HasIndex(l => l.AccountId);
    }
}
