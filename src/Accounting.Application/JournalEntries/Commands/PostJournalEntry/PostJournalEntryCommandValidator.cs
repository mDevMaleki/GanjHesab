using FluentValidation;

namespace Accounting.Application.JournalEntries.Commands.PostJournalEntry;

public class PostJournalEntryCommandValidator : AbstractValidator<PostJournalEntryCommand>
{
    public PostJournalEntryCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
    }
}
