using System.ComponentModel.DataAnnotations;
using PersonDirectory.Core.Domain.Entities.Person.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace PersonDirectory.EntryPoint.Models;

[SwaggerSchema(Description = "Request payload for creating a person.")]
public class CreatePersonRequest
{
    [SwaggerSchema(Description = "Person's first name.")]
    [Required]
    public string FirstName { get; set; } = default!;

    [SwaggerSchema(Description = "Person's last name.")]
    [Required]
    public string LastName { get; set; } = default!;

    [SwaggerSchema(Description = "Person's gender.")]
    [Required]
    public Gender Gender { get; set; }

    [SwaggerSchema(Description = "11-digit personal number.")]
    [Required, StringLength(11, MinimumLength = 11, ErrorMessage = "Person.PersonalNumber.Invalid")]
    public string PersonalNumber { get; set; } = default!;

    [SwaggerSchema(Description = "Person's birth date.")]
    [Required]
    public DateOnly BirthDate { get; set; }

    [SwaggerSchema(Description = "Identifier of the city assigned to the person.")]
    [Required]
    public int CityId { get; set; }

    [SwaggerSchema(Description = "Optional list of phone numbers for the person.")]
    public List<PhoneRequest>? Phones { get; set; }
}