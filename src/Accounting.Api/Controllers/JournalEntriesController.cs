using Accounting.Application.JournalEntries.Commands.CreateJournalEntry;
using Accounting.Application.JournalEntries.Commands.PostJournalEntry;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Api.Controllers;

[Route("api/[controller]")]
public class JournalEntriesController : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateJournalEntryCommand command)
    {
        var result = await Mediator.Send(command);
        return HandleResult(result, id => Created($"/api/journal-entries/{id}", new { id }));
    }

    [HttpPost("{id:guid}/post")]
    public async Task<IActionResult> Post(Guid id)
    {
        var result = await Mediator.Send(new PostJournalEntryCommand(id));
        return HandleResult(result);
    }
}
