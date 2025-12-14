using Accounting.Application.Accounts.Dto;
using Accounting.Application.Common.Interfaces;
using Accounting.Application.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Accounts.Queries.GetAccountTree;

public record GetAccountTreeQuery : IRequest<Result<IReadOnlyCollection<AccountTreeItemDto>>>;

public class GetAccountTreeQueryHandler(IApplicationDbContext context)
    : IRequestHandler<GetAccountTreeQuery, Result<IReadOnlyCollection<AccountTreeItemDto>>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result<IReadOnlyCollection<AccountTreeItemDto>>> Handle(
        GetAccountTreeQuery request,
        CancellationToken cancellationToken)
    {
        var accounts = await _context.Accounts
            .AsNoTracking()
            .OrderBy(a => a.Code)
            .ToListAsync(cancellationToken);

        var lookup = accounts.ToDictionary(a => a.Id, a => new AccountTreeItemDto(
            a.Id,
            a.Code,
            a.Title,
            a.Type,
            a.Nature,
            a.Level,
            a.ParentId,
            a.IsActive,
            new List<AccountTreeItemDto>()));

        var roots = new List<AccountTreeItemDto>();
        foreach (var account in accounts)
        {
            var node = lookup[account.Id];
            if (account.ParentId.HasValue && lookup.TryGetValue(account.ParentId.Value, out var parentNode))
            {
                parentNode.Children.Add(node);
            }
            else
            {
                roots.Add(node);
            }
        }

        return Result.Success<IReadOnlyCollection<AccountTreeItemDto>>(roots);
    }
}
