using Accounting.Domain.Enums;

namespace Accounting.Application.Accounts.Dto;

public record AccountTreeItemDto(
    Guid Id,
    string Code,
    string Title,
    AccountType Type,
    AccountNature Nature,
    int Level,
    Guid? ParentId,
    bool IsActive,
    List<AccountTreeItemDto> Children);
