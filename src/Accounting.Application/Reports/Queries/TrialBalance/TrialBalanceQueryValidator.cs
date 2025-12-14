using FluentValidation;

namespace Accounting.Application.Reports.Queries.TrialBalance;

public class TrialBalanceQueryValidator : AbstractValidator<TrialBalanceQuery>
{
    public TrialBalanceQueryValidator()
    {
        RuleFor(x => x.FiscalYearId)
            .NotEmpty();

        RuleFor(x => x.To)
            .GreaterThanOrEqualTo(x => x.From);
    }
}
