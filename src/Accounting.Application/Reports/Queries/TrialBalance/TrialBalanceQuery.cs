using Accounting.Application.Common.Interfaces;
using Accounting.Application.Common.Models;
using Accounting.Application.Reports.Dto;
using Accounting.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Reports.Queries.TrialBalance;

public record TrialBalanceQuery(Guid FiscalYearId, DateOnly From, DateOnly To)
    : IRequest<Result<IReadOnlyCollection<TrialBalanceItemDto>>>;

public class TrialBalanceQueryHandler(IApplicationDbContext context)
    : IRequestHandler<TrialBalanceQuery, Result<IReadOnlyCollection<TrialBalanceItemDto>>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result<IReadOnlyCollection<TrialBalanceItemDto>>> Handle(
        TrialBalanceQuery request,
        CancellationToken cancellationToken)
    {
        var fiscalYearExists = await _context.FiscalYears
            .AnyAsync(fy => fy.Id == request.FiscalYearId, cancellationToken);

        if (!fiscalYearExists)
        {
            return Result.Failure<IReadOnlyCollection<TrialBalanceItemDto>>("Fiscal year not found.");
        }

        var items = await _context.JournalEntries
            .Where(e => e.FiscalYearId == request.FiscalYearId)
            .Where(e => e.Status == JournalEntryStatus.Posted)
            .Where(e => e.Date >= request.From && e.Date <= request.To)
            .SelectMany(e => e.Lines, (entry, line) => new { entry, line })
            .Join(
                _context.Accounts,
                combined => combined.line.AccountId,
                account => account.Id,
                (combined, account) => new { combined.entry, combined.line, account })
            .GroupBy(x => new { x.account.Id, x.account.Code, x.account.Title, x.account.Nature })
            .Select(g => new TrialBalanceItemDto(
                g.Key.Id,
                g.Key.Code,
                g.Key.Title,
                g.Key.Nature,
                g.Sum(x => x.line.Debit),
                g.Sum(x => x.line.Credit)))
            .OrderBy(i => i.AccountCode)
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyCollection<TrialBalanceItemDto>>(items);
    }
}
