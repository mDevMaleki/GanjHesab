using Accounting.Domain.Enums;
using Accounting.Domain.Exceptions;

namespace Accounting.Domain.Entities;

public class JournalEntry
{
    private readonly List<JournalEntryLine> _lines = new();

    private JournalEntry()
    {
    }

    private JournalEntry(Guid id, long entryNo, Guid fiscalYearId, DateOnly date, string description, IEnumerable<JournalEntryLine> lines)
    {
        if (fiscalYearId == Guid.Empty)
        {
            throw new DomainException("Fiscal year is required.");
        }

        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("Description is required.");
        }

        if (lines is null)
        {
            throw new DomainException("Journal entry lines are required.");
        }

        Id = id;
        EntryNo = entryNo;
        FiscalYearId = fiscalYearId;
        Date = date;
        Description = description.Trim();
        Status = JournalEntryStatus.Draft;

        foreach (var line in lines)
        {
            AddLineInternal(line);
        }

        EnsureBalanced();
    }

    public Guid Id { get; private set; }

    public long EntryNo { get; private set; }

    public Guid FiscalYearId { get; private set; }

    public DateOnly Date { get; private set; }

    public string Description { get; private set; } = string.Empty;

    public JournalEntryStatus Status { get; private set; }

    public IReadOnlyCollection<JournalEntryLine> Lines => _lines.AsReadOnly();

    public static JournalEntry Create(long entryNo, Guid fiscalYearId, DateOnly date, string description, IEnumerable<JournalEntryLine> lines)
    {
        return new JournalEntry(Guid.NewGuid(), entryNo, fiscalYearId, date, description, lines);
    }

    public void AddLine(JournalEntryLine line)
    {
        EnsureEditable();
        AddLineInternal(line);
        EnsureBalanced();
    }

    public void ReplaceLines(IEnumerable<JournalEntryLine> lines)
    {
        EnsureEditable();
        _lines.Clear();
        foreach (var line in lines)
        {
            AddLineInternal(line);
        }

        EnsureBalanced();
    }

    public void UpdateDescription(string description)
    {
        EnsureEditable();
        if (string.IsNullOrWhiteSpace(description))
        {
            throw new DomainException("Description is required.");
        }

        Description = description.Trim();
    }

    public void Post()
    {
        EnsureBalanced();
        Status = JournalEntryStatus.Posted;
    }

    public void Void()
    {
        Status = JournalEntryStatus.Void;
    }

    private void AddLineInternal(JournalEntryLine line)
    {
        if (line is null)
        {
            throw new DomainException("Line cannot be null.");
        }

        line.AssignToEntry(Id);
        _lines.Add(line);
    }

    private void EnsureEditable()
    {
        if (Status != JournalEntryStatus.Draft)
        {
            throw new DomainException("Only draft journal entries can be modified.");
        }
    }

    private void EnsureBalanced()
    {
        if (_lines.Count == 0)
        {
            throw new DomainException("Journal entry requires at least one line.");
        }

        var totalDebit = _lines.Sum(l => l.Debit);
        var totalCredit = _lines.Sum(l => l.Credit);

        if (totalDebit <= 0 || totalCredit <= 0)
        {
            throw new DomainException("Journal entry totals must be greater than zero.");
        }

        if (totalDebit != totalCredit)
        {
            throw new DomainException("Journal entry is not balanced.");
        }
    }
}
