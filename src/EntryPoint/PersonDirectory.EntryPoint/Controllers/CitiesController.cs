using Microsoft.AspNetCore.Mvc;
using PersonDirectory.Core.Application.Ports.Driver;
using PersonDirectory.EntryPoint.Controllers.Base;
using Swashbuckle.AspNetCore.Annotations;

namespace PersonDirectory.EntryPoint.Controllers.CitiesController;

[ApiController]
[Route("api/cities")]
public sealed class CitiesController : BaseCitiesController
{
//---------------------------------------------------------------------------------------------------------------------
    [HttpGet]
    [ResponseCache(Duration = 60 * 60 * 24 * 30)]
    [SwaggerOperation(Summary = list_cities_summary, Description = list_cities_description)]
    public async Task<IActionResult> List([FromServices] ICityUseCase uc, CancellationToken ct)
        => Ok(await uc.ListAsync(ct));
//---------------------------------------------------------------------------------------------------------------------
}
