using FluentValidation;

namespace Accounting.Application.JournalEntries.Commands.CreateJournalEntry;

public class CreateJournalEntryCommandValidator : AbstractValidator<CreateJournalEntryCommand>
{
    public CreateJournalEntryCommandValidator()
    {
        RuleFor(x => x.FiscalYearId)
            .NotEmpty();

        RuleFor(x => x.Date)
            .NotEmpty();

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Lines)
            .NotNull()
            .Must(lines => lines.Count > 0)
            .WithMessage("At least one journal entry line is required.");

        RuleForEach(x => x.Lines)
            .SetValidator(new JournalEntryLineDtoValidator());
    }
}

public class JournalEntryLineDtoValidator : AbstractValidator<JournalEntryLineDto>
{
    public JournalEntryLineDtoValidator()
    {
        RuleFor(x => x.AccountId)
            .NotEmpty();

        RuleFor(x => x.Debit)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x.Credit)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x)
            .Must(line => (line.Debit > 0 && line.Credit == 0) || (line.Credit > 0 && line.Debit == 0))
            .WithMessage("Each line must have either debit or credit amount, not both.");
    }
}
