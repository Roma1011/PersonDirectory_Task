using PersonDirectory.Core.Domain.Base;
using PersonDirectory.Core.Domain.Entities.PersonRelation.Enums;

namespace PersonDirectory.Core.Domain.Entities.PersonRelation;

internal sealed class PersonRelation : Entity<int>
{
    public int          PersonId        { get; private set; }
    public int          RelatedPersonId { get; private set; }
    public RelationType Type            { get; private set; }

    private PersonRelation()
    {
    }

    public PersonRelation(int personId, int relatedPersonId, RelationType type)
    {
        PersonId = personId;
        RelatedPersonId = relatedPersonId;
        Type = type;
    }
}