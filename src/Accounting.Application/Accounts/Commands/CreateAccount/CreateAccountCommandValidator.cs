using Accounting.Domain.Enums;
using FluentValidation;

namespace Accounting.Application.Accounts.Commands.CreateAccount;

public class CreateAccountCommandValidator : AbstractValidator<CreateAccountCommand>
{
    public CreateAccountCommandValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Type)
            .IsInEnum();

        RuleFor(x => x.Nature)
            .IsInEnum();

        RuleFor(x => x.ParentId)
            .NotEqual(Guid.Empty)
            .When(x => x.ParentId.HasValue);

        RuleFor(x => x)
            .Must(HaveConsistentNatureWithType)
            .WithMessage("Account nature should align with account type.");
    }

    private static bool HaveConsistentNatureWithType(CreateAccountCommand command)
    {
        return command.Type switch
        {
            AccountType.Asset or AccountType.Expense => command.Nature == AccountNature.Debit,
            AccountType.Liability or AccountType.Equity or AccountType.Revenue => command.Nature == AccountNature.Credit,
            _ => true,
        };
    }
}
