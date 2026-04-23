using Microsoft.AspNetCore.Mvc;
using PersonDirectory.Core.Application.Ports.Driver;
using PersonDirectory.Core.Domain.Entities.Person.Enums;
using PersonDirectory.Core.Domain.Entities.PersonRelation.Enums;
using PersonDirectory.Core.UseCase.DTOs;
using PersonDirectory.EntryPoint.Controllers.Base;
using PersonDirectory.EntryPoint.Filters;
using PersonDirectory.EntryPoint.Models;
using Swashbuckle.AspNetCore.Annotations;

namespace PersonDirectory.EntryPoint.Controllers.PersonsController;

[ApiController]
[Route("api/persons")]
[ValidateModel]
public sealed class PersonsController(IPersonUseCase uc) : BasePersonsController
{
//-------------------------------------------------------------------------------------------------------------------------
    [HttpPost]
    [SwaggerOperation(Summary = create_person_summary, Description = create_person_description)]
    public async Task<IActionResult> Create([FromBody] CreatePersonRequest r, CancellationToken ct)
    {
        var id = await uc.CreateAsync(new CreatePersonDto(
            r.FirstName, r.LastName, r.Gender, r.PersonalNumber, r.BirthDate, r.CityId,
            r.Phones?.Select(p => new PhoneDto(p.Type, p.Number)).ToList()), ct);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

//-------------------------------------------------------------------------------------------------------------------------
    [HttpPut("{id:int}")]
    [SwaggerOperation(Summary = update_person_summary, Description = update_person_description)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdatePersonRequest r, CancellationToken ct)
    {
        await uc.UpdateAsync(new UpdatePersonDto(
            id, r.FirstName, r.LastName, r.Gender, r.PersonalNumber, r.BirthDate, r.CityId,
            r.Phones?.Select(p => new PhoneDto(p.Type, p.Number)).ToList()), ct);
        return NoContent();
    }

//-------------------------------------------------------------------------------------------------------------------------
    [HttpDelete("{id:int}")]
    [SwaggerOperation(Summary = delete_person_summary, Description = delete_person_description)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await uc.DeleteAsync(id, ct);
        return NoContent();
    }

//-------------------------------------------------------------------------------------------------------------------------
    [HttpGet("{id:int}")]
    [SwaggerOperation(Summary = get_person_summary, Description = get_person_description)]
    public async Task<ActionResult<PersonDetailsDto>> GetById(int id, CancellationToken ct)
        => Ok(await uc.GetByIdAsync(id, ct));

//-------------------------------------------------------------------------------------------------------------------------
    [HttpPost("{id:int}/image")]
    [RequestSizeLimit(10_000_000)]
    [SwaggerOperation(Summary = upload_image_summary, Description = upload_image_description)]
    public async Task<IActionResult> UploadImage(int id, IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0) return BadRequest(new { message = "Image.Invalid" });
        await using var s = file.OpenReadStream();
        var path = await uc.UploadImageAsync(id, s, file.FileName, ct);
        return Ok(new { imagePath = path });
    }

//-------------------------------------------------------------------------------------------------------------------------
    [HttpPost("{id:int}/relations")]
    [SwaggerOperation(Summary = add_relation_summary, Description = add_relation_description)]
    public async Task<IActionResult> AddRelation(int id, [FromBody] AddRelationRequest r, CancellationToken ct)
    {
        await uc.AddRelationAsync(id, r.RelatedPersonId, r.Type, ct);
        return NoContent();
    }

//-------------------------------------------------------------------------------------------------------------------------
    [HttpDelete("{id:int}/relations/{relatedId:int}/{type}")]
    [SwaggerOperation(Summary = remove_relation_summary, Description = remove_relation_description)]
    public async Task<IActionResult> RemoveRelation(int id, int relatedId, RelationType type, CancellationToken ct)
    {
        await uc.RemoveRelationAsync(id, relatedId, type, ct);
        return NoContent();
    }

//-------------------------------------------------------------------------------------------------------------------------
    [HttpGet]
    [SwaggerOperation(Summary = search_persons_summary, Description = search_persons_description)]
    public async Task<ActionResult<PagedResult<PersonListItemDto>>> Search(
        [FromQuery] string? quick,
        [FromQuery] string? firstName, [FromQuery] string? lastName, [FromQuery] string? personalNumber,
        [FromQuery] Gender? gender, [FromQuery] int? cityId,
        [FromQuery] DateOnly? birthDateFrom, [FromQuery] DateOnly? birthDateTo,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken ct = default)
    {
        var q = new PersonSearchQuery(quick, firstName, lastName, personalNumber,
            gender, cityId, birthDateFrom, birthDateTo, page, pageSize);
        return Ok(await uc.SearchAsync(q, ct));
    }
//-------------------------------------------------------------------------------------------------------------------------
}
