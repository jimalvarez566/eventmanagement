using EventManagement.Api.Models;

namespace EventManagement.Api.Services;

public enum RegistrationCreateResult
{
    Created,
    EventNotFound,
    UserNotFound,
    AlreadyRegistered
}

public interface IRegistrationService
{
    (RegistrationCreateResult Result, Registration? Registration) CreateRegistration(Guid eventId, Guid userId, string? status);
}
