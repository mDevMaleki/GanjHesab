using Accounting.Application.FiscalYears.Commands.CreateFiscalYear;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Api.Controllers;

[Route("api/[controller]")]
public class FiscalYearsController : ApiControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateFiscalYearCommand command)
    {
        var result = await Mediator.Send(command);
        return HandleResult(result, id => Created($"/api/fiscal-years/{id}", new { id }));
    }
}
