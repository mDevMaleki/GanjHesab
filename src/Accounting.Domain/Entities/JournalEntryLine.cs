using Accounting.Domain.Exceptions;

namespace Accounting.Domain.Entities;

public class JournalEntryLine
{
    private JournalEntryLine()
    {
    }

    private JournalEntryLine(Guid accountId, string? description, decimal debit, decimal credit)
    {
        if (accountId == Guid.Empty)
        {
            throw new DomainException("Account is required for journal entry line.");
        }

        if (debit < 0 || credit < 0)
        {
            throw new DomainException("Debit or credit cannot be negative.");
        }

        if ((debit == 0 && credit == 0) || (debit > 0 && credit > 0))
        {
            throw new DomainException("Exactly one of debit or credit must be greater than zero.");
        }

        Id = Guid.NewGuid();
        AccountId = accountId;
        Description = description?.Trim();
        Debit = decimal.Round(debit, 2);
        Credit = decimal.Round(credit, 2);
    }

    public Guid Id { get; private set; }

    public Guid JournalEntryId { get; private set; }

    public Guid AccountId { get; private set; }

    public string? Description { get; private set; }

    public decimal Debit { get; private set; }

    public decimal Credit { get; private set; }

    internal void AssignToEntry(Guid entryId)
    {
        if (entryId == Guid.Empty)
        {
            throw new DomainException("Journal entry id is required for line assignment.");
        }

        if (JournalEntryId != Guid.Empty && JournalEntryId != entryId)
        {
            throw new DomainException("Journal entry line is already attached to a different entry.");
        }

        JournalEntryId = entryId;
    }

    public static JournalEntryLine DebitLine(Guid accountId, decimal amount, string? description = null)
    {
        return new JournalEntryLine(accountId, description, amount, 0);
    }

    public static JournalEntryLine CreditLine(Guid accountId, decimal amount, string? description = null)
    {
        return new JournalEntryLine(accountId, description, 0, amount);
    }
}
