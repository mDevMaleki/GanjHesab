using Accounting.Application.Common.Interfaces;
using Accounting.Application.Common.Models;
using Accounting.Domain.Entities;
using Accounting.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.JournalEntries.Commands.CreateJournalEntry;

public record JournalEntryLineDto(Guid AccountId, decimal Debit, decimal Credit, string? Description);

public record CreateJournalEntryCommand(
    Guid FiscalYearId,
    DateOnly Date,
    string Description,
    IReadOnlyCollection<JournalEntryLineDto> Lines) : IRequest<Result<Guid>>;

public class CreateJournalEntryCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateJournalEntryCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result<Guid>> Handle(CreateJournalEntryCommand request, CancellationToken cancellationToken)
    {
        var fiscalYear = await _context.FiscalYears
            .FirstOrDefaultAsync(fy => fy.Id == request.FiscalYearId, cancellationToken);

        if (fiscalYear is null)
        {
            return Result.Failure<Guid>("Fiscal year not found.");
        }

        if (fiscalYear.IsClosed)
        {
            return Result.Failure<Guid>("Fiscal year is closed.");
        }

        if (request.Date < fiscalYear.StartDate || request.Date > fiscalYear.EndDate)
        {
            return Result.Failure<Guid>("Journal entry date must be within the fiscal year.");
        }

        var accountIds = request.Lines.Select(l => l.AccountId).ToList();
        var existingAccounts = await _context.Accounts
            .Where(a => accountIds.Contains(a.Id))
            .Select(a => a.Id)
            .ToListAsync(cancellationToken);

        var missingAccount = accountIds.FirstOrDefault(id => !existingAccounts.Contains(id));
        if (missingAccount != Guid.Empty)
        {
            return Result.Failure<Guid>($"Account {missingAccount} not found.");
        }

        var lastEntryNo = await _context.JournalEntries
            .Where(e => e.FiscalYearId == request.FiscalYearId)
            .Select(e => (long?)e.EntryNo)
            .MaxAsync(cancellationToken) ?? 0;

        var lines = request.Lines.Select(line =>
            line.Debit > 0
                ? JournalEntryLine.DebitLine(line.AccountId, line.Debit, line.Description)
                : JournalEntryLine.CreditLine(line.AccountId, line.Credit, line.Description))
            .ToList();

        var entry = JournalEntry.Create(lastEntryNo + 1, request.FiscalYearId, request.Date, request.Description, lines);

        _context.JournalEntries.Add(entry);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(entry.Id);
    }
}
