using Accounting.Domain.Entities;
using Accounting.Domain.Enums;
using Accounting.Domain.Exceptions;

namespace Accounting.Tests.Domain;

public class AccountTests
{
    [Fact]
    public void Create_Should_Set_Defaults()
    {
        var account = Account.Create("1000", "Cash", AccountType.Asset, AccountNature.Debit);

        account.Level.Should().Be(1);
        account.IsActive.Should().BeTrue();
        account.ParentId.Should().BeNull();
    }

    [Fact]
    public void UpdateHierarchy_Should_Set_Parent_And_Level()
    {
        var root = Account.Create("1000", "Root", AccountType.Asset, AccountNature.Debit);
        var child = Account.Create("1100", "Child", AccountType.Asset, AccountNature.Debit);

        child.UpdateHierarchy(root);

        child.ParentId.Should().Be(root.Id);
        child.Level.Should().Be(root.Level + 1);
    }

    [Fact]
    public void UpdateHierarchy_Should_Detect_Loop()
    {
        var root = Account.Create("1000", "Root", AccountType.Asset, AccountNature.Debit);
        var child = Account.Create("1100", "Child", AccountType.Asset, AccountNature.Debit);

        child.UpdateHierarchy(root);

        var act = () => root.UpdateHierarchy(child, new[] { child.Id });

        act.Should().Throw<DomainException>().WithMessage("*loop*");
    }
}
