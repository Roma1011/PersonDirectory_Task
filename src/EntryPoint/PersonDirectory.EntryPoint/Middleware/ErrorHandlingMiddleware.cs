using System.Net;
using System.Text.Json;
using PersonDirectory.Core.Exceptions;
using PersonDirectory.Core.UseCase.Ports.Driven.Localization;

namespace PersonDirectory.EntryPoint.Middleware;

public sealed class ErrorHandlingMiddleware
{
    private readonly RequestDelegate                  _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext ctx, ILocalizer L)
    {
        try
        {
            await _next(ctx);
        }
        catch (ValidationException vex)
        {
            await Write(ctx, HttpStatusCode.BadRequest, new
            {
                message = L[vex.ResourceKey, vex.Args],
                errors = vex.Errors.ToDictionary(k => k.Key, v => v.Value.Select(e => L[e]).ToArray())
            });
        }
        catch (NotFoundException nf)
        {
            await Write(ctx, HttpStatusCode.NotFound, new { message = L[nf.ResourceKey, nf.Args] });
        }
        catch (DomainException dex)
        {
            await Write(ctx, HttpStatusCode.BadRequest, new { message = L[dex.ResourceKey, dex.Args] });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception on {Path}", ctx.Request.Path);
            await Write(ctx, HttpStatusCode.InternalServerError, new { message = L["Server.Error"] });
        }
    }

    private static Task Write(HttpContext ctx, HttpStatusCode code, object body)
    {
        ctx.Response.StatusCode = (int)code;
        ctx.Response.ContentType = "application/json";
        return ctx.Response.WriteAsync(JsonSerializer.Serialize(body));
    }
}