using Accounting.Domain.Exceptions;

namespace Accounting.Domain.Entities;

public class FiscalYear
{
    private FiscalYear()
    {
    }

    private FiscalYear(Guid id, string title, DateOnly startDate, DateOnly endDate)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Fiscal year title is required.");
        }

        if (endDate <= startDate)
        {
            throw new DomainException("Fiscal year end date must be after start date.");
        }

        Id = id;
        Title = title.Trim();
        StartDate = startDate;
        EndDate = endDate;
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public DateOnly StartDate { get; private set; }

    public DateOnly EndDate { get; private set; }

    public bool IsClosed { get; private set; }

    public static FiscalYear Create(string title, DateOnly startDate, DateOnly endDate)
    {
        return new FiscalYear(Guid.NewGuid(), title, startDate, endDate);
    }

    public void Close()
    {
        IsClosed = true;
    }
}
