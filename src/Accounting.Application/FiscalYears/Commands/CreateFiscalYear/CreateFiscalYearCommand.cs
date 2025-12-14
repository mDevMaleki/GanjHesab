using Accounting.Application.Common.Interfaces;
using Accounting.Application.Common.Models;
using Accounting.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.FiscalYears.Commands.CreateFiscalYear;

public record CreateFiscalYearCommand(string Title, DateOnly StartDate, DateOnly EndDate)
    : IRequest<Result<Guid>>;

public class CreateFiscalYearCommandHandler(IApplicationDbContext context)
    : IRequestHandler<CreateFiscalYearCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result<Guid>> Handle(CreateFiscalYearCommand request, CancellationToken cancellationToken)
    {
        var overlaps = await _context.FiscalYears.AnyAsync(
            fy => fy.StartDate <= request.EndDate && fy.EndDate >= request.StartDate,
            cancellationToken);

        if (overlaps)
        {
            return Result.Failure<Guid>("Fiscal year overlaps an existing period.");
        }

        var fiscalYear = FiscalYear.Create(request.Title, request.StartDate, request.EndDate);
        _context.FiscalYears.Add(fiscalYear);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(fiscalYear.Id);
    }
}
