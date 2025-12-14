using Accounting.Application.Reports.Queries.TrialBalance;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Api.Controllers;

[Route("api/[controller]")]
public class ReportsController : ApiControllerBase
{
    [HttpGet("trial-balance")]
    public async Task<IActionResult> GetTrialBalance([FromQuery] Guid fiscalYearId, [FromQuery] DateOnly from, [FromQuery] DateOnly to)
    {
        var result = await Mediator.Send(new TrialBalanceQuery(fiscalYearId, from, to));
        return HandleResult(result);
    }
}
