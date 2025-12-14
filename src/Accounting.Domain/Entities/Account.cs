using Accounting.Domain.Enums;
using Accounting.Domain.Exceptions;

namespace Accounting.Domain.Entities;

public class Account
{
    private Account()
    {
    }

    private Account(Guid id, string code, string title, AccountType type, AccountNature nature, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Account code is required.");
        }

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new DomainException("Account title is required.");
        }

        Id = id;
        Code = code.Trim();
        Title = title.Trim();
        Type = type;
        Nature = nature;
        IsActive = isActive;
        Level = 1;
    }

    public Guid Id { get; private set; }

    public string Code { get; private set; } = string.Empty;

    public string Title { get; private set; } = string.Empty;

    public AccountType Type { get; private set; }

    public AccountNature Nature { get; private set; }

    public Guid? ParentId { get; private set; }

    public int Level { get; private set; }

    public bool IsActive { get; private set; }

    public static Account Create(string code, string title, AccountType type, AccountNature nature, bool isActive = true)
    {
        return new Account(Guid.NewGuid(), code, title, type, nature, isActive);
    }

    public void UpdateHierarchy(Account? parent, IReadOnlyCollection<Guid>? ancestorIds = null)
    {
        ancestorIds ??= Array.Empty<Guid>();
        if (parent is null)
        {
            Level = 1;
            ParentId = null;
            return;
        }

        if (parent.Id == Id)
        {
            throw new DomainException("Account cannot be its own parent.");
        }

        if (ancestorIds.Contains(Id))
        {
            throw new DomainException("Hierarchy loop detected.");
        }

        ParentId = parent.Id;
        Level = parent.Level + 1;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public void Activate()
    {
        IsActive = true;
    }
}
