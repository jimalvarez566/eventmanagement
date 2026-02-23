using EventManagement.Api.Models;
using EventManagement.Api.Repositories;

namespace EventManagement.Api.Services;

public class RegistrationService : IRegistrationService
{
    private readonly IRegistrationRepository _registrationRepository;

    public RegistrationService(IRegistrationRepository registrationRepository)
    {
        _registrationRepository = registrationRepository;
    }

    public (RegistrationCreateResult Result, Registration? Registration) CreateRegistration(Guid eventId, Guid userId, string? status)
    {
        if (!_registrationRepository.EventExists(eventId))
        {
            return (RegistrationCreateResult.EventNotFound, null);
        }

        if (!_registrationRepository.UserExists(userId))
        {
            return (RegistrationCreateResult.UserNotFound, null);
        }

        if (_registrationRepository.Exists(eventId, userId))
        {
            return (RegistrationCreateResult.AlreadyRegistered, null);
        }

        var registration = new Registration
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            UserId = userId,
            RegisteredAt = DateTime.UtcNow,
            Status = string.IsNullOrWhiteSpace(status) ? "Registered" : status
        };

        var created = _registrationRepository.Add(registration);
        return (RegistrationCreateResult.Created, created);
    }
}
