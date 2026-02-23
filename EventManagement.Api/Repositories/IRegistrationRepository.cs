using EventManagement.Api.Models;

namespace EventManagement.Api.Repositories;

public interface IRegistrationRepository
{
    bool EventExists(Guid eventId);
    bool UserExists(Guid userId);
    bool Exists(Guid eventId, Guid userId);
    Registration Add(Registration registration);
}
