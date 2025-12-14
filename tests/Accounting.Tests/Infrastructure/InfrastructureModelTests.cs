using Accounting.Domain.Entities;
using Accounting.Tests.TestUtils;
using Microsoft.EntityFrameworkCore;

namespace Accounting.Tests.Infrastructure;

public class InfrastructureModelTests
{
    [Fact]
    public void JournalEntryLine_Should_Define_Precision()
    {
        using var context = InMemoryDbContextFactory.Create();
        var entity = context.Model.FindEntityType(typeof(JournalEntryLine));

        entity.Should().NotBeNull();

        var debit = entity!.FindProperty(nameof(JournalEntryLine.Debit));
        var credit = entity.FindProperty(nameof(JournalEntryLine.Credit));

        debit.Should().NotBeNull();
        credit.Should().NotBeNull();

        debit!.GetPrecision().Should().Be(18);
        debit.GetScale().Should().Be(2);
        credit!.GetPrecision().Should().Be(18);
        credit.GetScale().Should().Be(2);
    }

    [Fact]
    public void JournalEntry_Should_Use_Field_Backed_Lines()
    {
        using var context = InMemoryDbContextFactory.Create();
        var entity = context.Model.FindEntityType(typeof(JournalEntry));

        entity.Should().NotBeNull();

        var navigation = entity!.FindNavigation(nameof(JournalEntry.Lines));
        navigation.Should().NotBeNull();
        navigation!.FieldInfo!.Name.Should().Be("_lines");
    }

    [Fact]
    public void Account_Code_Should_Be_Unique()
    {
        using var context = InMemoryDbContextFactory.Create();
        var entity = context.Model.FindEntityType(typeof(Account));

        entity.Should().NotBeNull();

        var index = entity!.GetIndexes()
            .FirstOrDefault(i => i.Properties.Any(p => p.Name == nameof(Account.Code)));

        index.Should().NotBeNull();
        index!.IsUnique.Should().BeTrue();
    }
}
