using Microsoft.AspNetCore.Mvc;
using PersonDirectory.Core.Application.Ports.Driver;
using PersonDirectory.EntryPoint.Controllers.Base;
using Swashbuckle.AspNetCore.Annotations;

namespace PersonDirectory.EntryPoint.Controllers.ReportsController;

[ApiController]
[Route("api/reports")]
public sealed class ReportsController : BaseReportsController
{
//---------------------------------------------------------------------------------------------------------------------
    [HttpGet("related-persons")]
    [SwaggerOperation(Summary = related_persons_summary, Description = related_persons_description)]
    public async Task<IActionResult> RelatedPersons([FromServices] IPersonUseCase uc, CancellationToken ct)
        => Ok(await uc.RelatedPersonsReportAsync(ct));
//---------------------------------------------------------------------------------------------------------------------
}
