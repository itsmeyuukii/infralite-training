using InfraLite.Api.Rules;
using Microsoft.AspNetCore.Mvc;

namespace InfraLite.Api.Controllers;

/// <summary>Shared helpers for the Roads, Road Sections and Bridges controllers.</summary>
[ApiController]
public abstract class InfraControllerBase : ControllerBase
{
    /// <summary>
    /// The name saved in CreatedBy / UpdatedBy. InfraLite has no login, so everyone is "trainee".
    /// MYPS takes this from the signed-in user instead.
    /// </summary>
    protected const string CurrentUser = "trainee";

    /// <summary>400 with the standard ASP.NET shape: { "errors": { "roadCode": ["..."] } }.</summary>
    protected ActionResult Invalid(ValidationErrors errors)
    {
        foreach (var (field, messages) in errors.All)
            foreach (var message in messages)
                ModelState.AddModelError(field, message);
        return ValidationProblem(ModelState);
    }

    /// <summary>409: the request is valid but would break the data, e.g. deleting a road that has sections.</summary>
    protected ActionResult Conflict(string detail) =>
        Problem(detail: detail, statusCode: StatusCodes.Status409Conflict, title: "This can't be done");

    /// <summary>404 with a readable message.</summary>
    protected ActionResult NotFound(string what, int id) =>
        Problem(detail: $"{what} {id} was not found.", statusCode: StatusCodes.Status404NotFound, title: "Not found");
}
