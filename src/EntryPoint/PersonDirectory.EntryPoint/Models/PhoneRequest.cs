using System.ComponentModel.DataAnnotations;
using PersonDirectory.Core.Domain.Entities.PhoneNumber.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace PersonDirectory.EntryPoint.Models;

[SwaggerSchema(Description = "Phone number payload.")]
public class PhoneRequest
{
    [SwaggerSchema(Description = "Phone number type.")]
    [Required]
    public PhoneType Type { get; set; }

    [SwaggerSchema(Description = "Phone number value.")]
    [Required, StringLength(50, MinimumLength = 4, ErrorMessage = "Person.Phone.Length")]
    public string Number { get; set; } = default!;
}