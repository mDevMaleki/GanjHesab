using Accounting.Application.Common.Interfaces;
using Accounting.Application.Common.Models;
using Accounting.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.JournalEntries.Commands.PostJournalEntry;

public record PostJournalEntryCommand(Guid Id) : IRequest<Result>;

public class PostJournalEntryCommandHandler(IApplicationDbContext context)
    : IRequestHandler<PostJournalEntryCommand, Result>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result> Handle(PostJournalEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await _context.JournalEntries
            .Include(e => e.Lines)
            .FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

        if (entry is null)
        {
            return Result.Failure("Journal entry not found.");
        }

        if (entry.Status != JournalEntryStatus.Draft)
        {
            return Result.Failure("Only draft journal entries can be posted.");
        }

        var fiscalYear = await _context.FiscalYears
            .FirstOrDefaultAsync(fy => fy.Id == entry.FiscalYearId, cancellationToken);

        if (fiscalYear is null || fiscalYear.IsClosed)
        {
            return Result.Failure("Fiscal year is closed or missing.");
        }

        entry.Post();
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
