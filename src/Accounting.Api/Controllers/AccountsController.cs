using Accounting.Application.Accounts.Commands.CreateAccount;
using Accounting.Application.Accounts.Queries.GetAccountTree;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Api.Controllers;

[Route("api/[controller]")]
public class AccountsController : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAccountCommand command)
    {
        var result = await Mediator.Send(command);
        return HandleResult(result, id => Created($"/api/accounts/{id}", new { id }));
    }

    [HttpGet("tree")]
    public async Task<IActionResult> GetTree()
    {
        var result = await Mediator.Send(new GetAccountTreeQuery());
        return HandleResult(result);
    }
}
