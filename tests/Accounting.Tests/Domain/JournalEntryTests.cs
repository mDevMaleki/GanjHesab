using Accounting.Domain.Entities;
using Accounting.Domain.Enums;
using Accounting.Domain.Exceptions;

namespace Accounting.Tests.Domain;

public class JournalEntryTests
{
    private readonly Guid _fiscalYearId = Guid.NewGuid();
    private readonly Guid _debitAccount = Guid.NewGuid();
    private readonly Guid _creditAccount = Guid.NewGuid();

    [Fact]
    public void Create_Should_Require_Balanced_Lines()
    {
        var lines = new[]
        {
            JournalEntryLine.DebitLine(_debitAccount, 100),
            JournalEntryLine.CreditLine(_creditAccount, 100)
        };

        var entry = JournalEntry.Create(1, _fiscalYearId, new DateOnly(2024, 1, 1), "Test", lines);

        entry.Status.Should().Be(JournalEntryStatus.Draft);
        entry.Lines.Should().HaveCount(2);
    }

    [Fact]
    public void Create_Should_Assign_Line_To_Entry()
    {
        var lines = new[]
        {
            JournalEntryLine.DebitLine(_debitAccount, 100),
            JournalEntryLine.CreditLine(_creditAccount, 100)
        };

        var entry = JournalEntry.Create(5, _fiscalYearId, new DateOnly(2024, 2, 1), "Test", lines);

        entry.Lines.Should().AllSatisfy(line => line.JournalEntryId.Should().Be(entry.Id));
    }

    [Fact]
    public void Create_Should_Throw_When_Not_Balanced()
    {
        var lines = new[]
        {
            JournalEntryLine.DebitLine(_debitAccount, 100),
            JournalEntryLine.CreditLine(_creditAccount, 50)
        };

        var act = () => JournalEntry.Create(1, _fiscalYearId, new DateOnly(2024, 1, 1), "Test", lines);

        act.Should().Throw<DomainException>().WithMessage("*balanced*");
    }

    [Fact]
    public void AddLine_Should_Rebalance()
    {
        var entry = JournalEntry.Create(1, _fiscalYearId, new DateOnly(2024, 1, 1), "Test",
            new[]
            {
                JournalEntryLine.DebitLine(_debitAccount, 50),
                JournalEntryLine.CreditLine(_creditAccount, 50)
            });

        entry.AddLine(JournalEntryLine.DebitLine(_debitAccount, 25));

        var act = () => entry.AddLine(JournalEntryLine.CreditLine(_creditAccount, 10));

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Post_Should_Block_Further_Changes()
    {
        var entry = JournalEntry.Create(1, _fiscalYearId, new DateOnly(2024, 1, 1), "Test",
            new[]
            {
                JournalEntryLine.DebitLine(_debitAccount, 100),
                JournalEntryLine.CreditLine(_creditAccount, 100)
            });

        entry.Post();

        var act = () => entry.AddLine(JournalEntryLine.DebitLine(_debitAccount, 10));

        act.Should().Throw<DomainException>().WithMessage("*draft*");
    }

    [Fact]
    public void Void_Should_Set_Status()
    {
        var entry = JournalEntry.Create(1, _fiscalYearId, new DateOnly(2024, 1, 1), "Test",
            new[]
            {
                JournalEntryLine.DebitLine(_debitAccount, 100),
                JournalEntryLine.CreditLine(_creditAccount, 100)
            });

        entry.Void();

        entry.Status.Should().Be(JournalEntryStatus.Void);
    }
}
