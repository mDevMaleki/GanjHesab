using Accounting.Application.Accounts.Commands.CreateAccount;
using Accounting.Application.Common.Models;
using Accounting.Application.FiscalYears.Commands.CreateFiscalYear;
using Accounting.Application.JournalEntries.Commands.CreateJournalEntry;
using Accounting.Application.JournalEntries.Commands.PostJournalEntry;
using Accounting.Application.Reports.Queries.TrialBalance;
using Accounting.Domain.Enums;
using Accounting.Tests.TestUtils;

namespace Accounting.Tests.Application;

public class ApplicationCommandTests
{
    [Fact]
    public async Task CreateAccount_Should_Fail_When_Code_Exists()
    {
        using var context = InMemoryDbContextFactory.Create();
        var handler = new CreateAccountCommandHandler(context);

        var firstResult = await handler.Handle(
            new CreateAccountCommand("100", "Cash", AccountType.Asset, AccountNature.Debit, null, true),
            CancellationToken.None);

        var duplicateResult = await handler.Handle(
            new CreateAccountCommand("100", "Bank", AccountType.Asset, AccountNature.Debit, null, true),
            CancellationToken.None);

        firstResult.Succeeded.Should().BeTrue();
        duplicateResult.Succeeded.Should().BeFalse();
    }

    [Fact]
    public async Task CreateJournalEntry_Should_Assign_Incremental_Number()
    {
        using var context = InMemoryDbContextFactory.Create();
        var fiscalYearHandler = new CreateFiscalYearCommandHandler(context);
        var fyId = (await fiscalYearHandler.Handle(
            new CreateFiscalYearCommand("FY1", new DateOnly(2024, 1, 1), new DateOnly(2024, 12, 31)),
            CancellationToken.None)).Value!;

        var accountHandler = new CreateAccountCommandHandler(context);
        var cashId = (await accountHandler.Handle(
            new CreateAccountCommand("110", "Cash", AccountType.Asset, AccountNature.Debit, null, true),
            CancellationToken.None)).Value!;
        var revenueId = (await accountHandler.Handle(
            new CreateAccountCommand("410", "Revenue", AccountType.Revenue, AccountNature.Credit, null, true),
            CancellationToken.None)).Value!;

        var handler = new CreateJournalEntryCommandHandler(context);

        var first = await handler.Handle(
            new CreateJournalEntryCommand(
                fyId,
                new DateOnly(2024, 1, 10),
                "Sale",
                new List<JournalEntryLineDto>
                {
                    new(cashId, 100, 0, "Cash"),
                    new(revenueId, 0, 100, "Revenue"),
                }),
            CancellationToken.None);

        var second = await handler.Handle(
            new CreateJournalEntryCommand(
                fyId,
                new DateOnly(2024, 2, 10),
                "Sale 2",
                new List<JournalEntryLineDto>
                {
                    new(cashId, 50, 0, "Cash"),
                    new(revenueId, 0, 50, "Revenue"),
                }),
            CancellationToken.None);

        first.Succeeded.Should().BeTrue();
        second.Succeeded.Should().BeTrue();

        var entries = context.JournalEntries.ToList();
        entries.Should().HaveCount(2);
        entries.Should().Contain(e => e.EntryNo == 1);
        entries.Should().Contain(e => e.EntryNo == 2);
    }

    [Fact]
    public async Task PostJournalEntry_Should_Require_Draft_Status()
    {
        using var context = InMemoryDbContextFactory.Create();
        var fiscalYearHandler = new CreateFiscalYearCommandHandler(context);
        var fyId = (await fiscalYearHandler.Handle(
            new CreateFiscalYearCommand("FY1", new DateOnly(2024, 1, 1), new DateOnly(2024, 12, 31)),
            CancellationToken.None)).Value!;

        var accountHandler = new CreateAccountCommandHandler(context);
        var cashId = (await accountHandler.Handle(
            new CreateAccountCommand("110", "Cash", AccountType.Asset, AccountNature.Debit, null, true),
            CancellationToken.None)).Value!;
        var revenueId = (await accountHandler.Handle(
            new CreateAccountCommand("410", "Revenue", AccountType.Revenue, AccountNature.Credit, null, true),
            CancellationToken.None)).Value!;

        var createHandler = new CreateJournalEntryCommandHandler(context);
        var entryId = (await createHandler.Handle(
            new CreateJournalEntryCommand(
                fyId,
                new DateOnly(2024, 3, 1),
                "Sale",
                new List<JournalEntryLineDto>
                {
                    new(cashId, 75, 0, "Cash"),
                    new(revenueId, 0, 75, "Revenue"),
                }),
            CancellationToken.None)).Value!;

        var postHandler = new PostJournalEntryCommandHandler(context);
        var firstPost = await postHandler.Handle(new PostJournalEntryCommand(entryId), CancellationToken.None);
        var secondPost = await postHandler.Handle(new PostJournalEntryCommand(entryId), CancellationToken.None);

        firstPost.Should().BeOfType<Result>();
        firstPost.Succeeded.Should().BeTrue();
        secondPost.Succeeded.Should().BeFalse();
    }

    [Fact]
    public async Task TrialBalance_Should_Summarize_Posted_Entries()
    {
        using var context = InMemoryDbContextFactory.Create();
        var fiscalYearHandler = new CreateFiscalYearCommandHandler(context);
        var fyId = (await fiscalYearHandler.Handle(
            new CreateFiscalYearCommand("FY1", new DateOnly(2024, 1, 1), new DateOnly(2024, 12, 31)),
            CancellationToken.None)).Value!;

        var accountHandler = new CreateAccountCommandHandler(context);
        var cashId = (await accountHandler.Handle(
            new CreateAccountCommand("110", "Cash", AccountType.Asset, AccountNature.Debit, null, true),
            CancellationToken.None)).Value!;
        var revenueId = (await accountHandler.Handle(
            new CreateAccountCommand("410", "Revenue", AccountType.Revenue, AccountNature.Credit, null, true),
            CancellationToken.None)).Value!;

        var createHandler = new CreateJournalEntryCommandHandler(context);
        var entryId = (await createHandler.Handle(
            new CreateJournalEntryCommand(
                fyId,
                new DateOnly(2024, 4, 1),
                "Sale",
                new List<JournalEntryLineDto>
                {
                    new(cashId, 200, 0, null),
                    new(revenueId, 0, 200, null),
                }),
            CancellationToken.None)).Value!;

        var postHandler = new PostJournalEntryCommandHandler(context);
        await postHandler.Handle(new PostJournalEntryCommand(entryId), CancellationToken.None);

        var queryHandler = new TrialBalanceQueryHandler(context);
        var result = await queryHandler.Handle(
            new TrialBalanceQuery(fyId, new DateOnly(2024, 1, 1), new DateOnly(2024, 12, 31)),
            CancellationToken.None);

        result.Succeeded.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Should().Contain(i => i.AccountId == cashId && i.Debit == 200 && i.Credit == 0);
        result.Value!.Should().Contain(i => i.AccountId == revenueId && i.Credit == 200 && i.Debit == 0);
    }
}
