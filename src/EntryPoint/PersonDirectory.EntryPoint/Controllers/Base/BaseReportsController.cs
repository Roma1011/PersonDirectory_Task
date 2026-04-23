using Microsoft.AspNetCore.Mvc;

namespace PersonDirectory.EntryPoint.Controllers.Base;

public abstract class BaseReportsController : ControllerBase
{
    protected const string related_persons_summary =
        "Retrieves a report of related persons and their relationship details.";

    protected const string related_persons_description = """
                                                         Retrieves a report of related persons and their relationship details.

                                                         This endpoint does not require route parameters, query parameters, or a request body.
                                                         """;
}