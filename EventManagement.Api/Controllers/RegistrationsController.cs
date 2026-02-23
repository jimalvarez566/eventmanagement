using EventManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EventManagement.Api.Controllers;

[ApiController]
[Route("api/events/{id:guid}/registrations")]
public class RegistrationsController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public RegistrationsController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost]
    public ActionResult RegisterToEvent(Guid id, [FromBody] CreateRegistrationRequest input)
    {
        if (input.UserId == Guid.Empty)
        {
            return BadRequest("UserId is required.");
        }

        var result = _registrationService.CreateRegistration(id, input.UserId, input.Status);

        return result.Result switch
        {
            RegistrationCreateResult.EventNotFound => NotFound("Event not found."),
            RegistrationCreateResult.UserNotFound => NotFound("User not found."),
            RegistrationCreateResult.AlreadyRegistered => NoContent(),
            RegistrationCreateResult.Created => Created($"/api/events/{id}/registrations/{result.Registration!.Id}", result.Registration),
            _ => BadRequest()
        };
    }
}

public class CreateRegistrationRequest
{
    public Guid UserId { get; set; }
    public string? Status { get; set; }
}
