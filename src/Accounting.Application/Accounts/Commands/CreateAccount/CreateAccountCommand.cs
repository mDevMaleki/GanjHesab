using Accounting.Application.Common.Interfaces;
using Accounting.Application.Common.Models;
using Accounting.Domain.Entities;
using Accounting.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Application.Accounts.Commands.CreateAccount;

public record CreateAccountCommand(
    string Code,
    string Title,
    AccountType Type,
    AccountNature Nature,
    Guid? ParentId,
    bool IsActive) : IRequest<Result<Guid>>;

public class CreateAccountCommandHandler(IApplicationDbContext context) : IRequestHandler<CreateAccountCommand, Result<Guid>>
{
    private readonly IApplicationDbContext _context = context;

    public async Task<Result<Guid>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        if (await _context.Accounts.AnyAsync(a => a.Code == request.Code.Trim(), cancellationToken))
        {
            return Result.Failure<Guid>("Account code must be unique.");
        }

        Account? parent = null;
        var ancestorIds = new List<Guid>();

        if (request.ParentId.HasValue)
        {
            parent = await _context.Accounts
                .FirstOrDefaultAsync(a => a.Id == request.ParentId.Value, cancellationToken);

            if (parent is null)
            {
                return Result.Failure<Guid>("Parent account not found.");
            }

            var currentParentId = parent.ParentId;
            while (currentParentId.HasValue)
            {
                ancestorIds.Add(currentParentId.Value);
                currentParentId = await _context.Accounts
                    .Where(a => a.Id == currentParentId.Value)
                    .Select(a => a.ParentId)
                    .FirstOrDefaultAsync(cancellationToken);
            }
        }

        var account = Account.Create(request.Code, request.Title, request.Type, request.Nature, request.IsActive);
        account.UpdateHierarchy(parent, ancestorIds);

        _context.Accounts.Add(account);
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success(account.Id);
    }
}
