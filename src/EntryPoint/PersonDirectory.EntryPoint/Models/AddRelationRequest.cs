using System.ComponentModel.DataAnnotations;
using PersonDirectory.Core.Domain.Entities.PersonRelation.Enums;
using Swashbuckle.AspNetCore.Annotations;

namespace PersonDirectory.EntryPoint.Models;

[SwaggerSchema(Description = "Request payload for adding a relation between two persons.")]
public class AddRelationRequest
{
    [SwaggerSchema(Description = "Identifier of the related person.")]
    [Required]
    public int RelatedPersonId { get; set; }

    [SwaggerSchema(Description = "Relation type to create.")]
    [Required]
    public RelationType Type { get; set; }
}