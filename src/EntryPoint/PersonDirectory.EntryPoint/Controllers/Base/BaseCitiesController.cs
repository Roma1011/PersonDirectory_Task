using Microsoft.AspNetCore.Mvc;

namespace PersonDirectory.EntryPoint.Controllers.Base;

public abstract class BaseCitiesController : ControllerBase
{
    protected const string list_cities_summary = "Retrieves a list of cities and returns them as a response.";

    protected const string list_cities_description = """
                                                     Retrieves a list of cities and returns them as a response.

                                                     This endpoint does not require route parameters, query parameters, or a request body.
                                                     """;
}