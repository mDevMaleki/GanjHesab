using FluentValidation;

namespace Accounting.Application.FiscalYears.Commands.CreateFiscalYear;

public class CreateFiscalYearCommandValidator : AbstractValidator<CreateFiscalYearCommand>
{
    public CreateFiscalYearCommandValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate);
    }
}
