using Swashbuckle.AspNetCore.Annotations;

namespace PersonDirectory.EntryPoint.Models;

[SwaggerSchema(Description = "Request payload for updating an existing person.")]
public class UpdatePersonRequest : CreatePersonRequest
{
}