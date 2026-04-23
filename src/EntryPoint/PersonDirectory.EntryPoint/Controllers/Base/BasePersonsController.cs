using Microsoft.AspNetCore.Mvc;

namespace PersonDirectory.EntryPoint.Controllers.Base;

public abstract class BasePersonsController : ControllerBase
{
    protected const string create_person_summary = "Creates a new person record with the specified details.";

    protected const string create_person_description = """
                                                       Creates a new person record with the specified details.

                                                       **Request body ([FromBody] CreatePersonRequest)**:
                                                       - `FirstName` (required): Person's first name.
                                                       - `LastName` (required): Person's last name.
                                                       - `Gender` (required): Person's gender.
                                                       - `PersonalNumber` (required): 11-digit personal number.
                                                       - `BirthDate` (required): Person's birth date.
                                                       - `CityId` (required): Identifier of the city assigned to the person.
                                                       - `Phones` (optional): Collection of phone numbers.

                                                       **Phones items (`PhoneRequest`)**:
                                                       - `Type` (required): Phone number type.
                                                       - `Number` (required): Phone number value.
                                                       """;

    protected const string update_person_summary =
        "Updates an existing person's information based on the provided data.";

    protected const string update_person_description = """
                                                       Updates an existing person's information based on the provided data.

                                                       **Route parameters**:
                                                       - `id` (required): Identifier of the person to update.

                                                       **Request body ([FromBody] UpdatePersonRequest)**:
                                                       - `FirstName` (required): Updated first name.
                                                       - `LastName` (required): Updated last name.
                                                       - `Gender` (required): Updated gender.
                                                       - `PersonalNumber` (required): Updated 11-digit personal number.
                                                       - `BirthDate` (required): Updated birth date.
                                                       - `CityId` (required): Updated city identifier.
                                                       - `Phones` (optional): Replacement collection of phone numbers.

                                                       **Phones items (`PhoneRequest`)**:
                                                       - `Type` (required): Phone number type.
                                                       - `Number` (required): Phone number value.
                                                       """;

    protected const string delete_person_summary = "Deletes a person based on the specified ID.";

    protected const string delete_person_description = """
                                                       Deletes a person based on the specified ID.

                                                       **Route parameters**:
                                                       - `id` (required): Identifier of the person to delete.
                                                       """;

    protected const string get_person_summary = "Retrieves the details of a person by their unique identifier.";

    protected const string get_person_description = """
                                                    Retrieves the details of a person by their unique identifier.

                                                    **Route parameters**:
                                                    - `id` (required): Identifier of the person to retrieve.
                                                    """;

    protected const string upload_image_summary = "Uploads an image for the specified person by their identifier.";

    protected const string upload_image_description = """
                                                      Uploads an image for the specified person by their identifier.

                                                      **Route parameters**:
                                                      - `id` (required): Identifier of the person whose image will be uploaded.

                                                      **Form data**:
                                                      - `file` (required): Image file to upload.
                                                      """;

    protected const string add_relation_summary = "Adds a relationship between a person and another related person.";

    protected const string add_relation_description = """
                                                      Adds a relationship between a person and another related person.

                                                      **Route parameters**:
                                                      - `id` (required): Identifier of the base person.

                                                      **Request body ([FromBody] AddRelationRequest)**:
                                                      - `RelatedPersonId` (required): Identifier of the related person.
                                                      - `Type` (required): Relation type to create.
                                                      """;

    protected const string remove_relation_summary = "Removes a relation of a specific type between two persons.";

    protected const string remove_relation_description = """
                                                         Removes a relation of a specific type between two persons.

                                                         **Route parameters**:
                                                         - `id` (required): Identifier of the base person.
                                                         - `relatedId` (required): Identifier of the related person.
                                                         - `type` (required): Relation type to remove.
                                                         """;

    protected const string search_persons_summary =
        "Searches for persons based on various filtering criteria and returns a paginated result.";

    protected const string search_persons_description = """
                                                        Searches for persons based on various filtering criteria and returns a paginated result.

                                                        **Query parameters**:
                                                        - `quick` (optional): Quick search text applied across major person fields.
                                                        - `firstName` (optional): Filter by first name.
                                                        - `lastName` (optional): Filter by last name.
                                                        - `personalNumber` (optional): Filter by personal number.
                                                        - `gender` (optional): Filter by gender.
                                                        - `cityId` (optional): Filter by city identifier.
                                                        - `birthDateFrom` (optional): Filter by birth date range start.
                                                        - `birthDateTo` (optional): Filter by birth date range end.
                                                        - `page` (required): 1-based page number.
                                                        - `pageSize` (required): Number of items per page.
                                                        """;
}