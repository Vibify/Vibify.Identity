namespace Vibify.Identity.Events.Features.UserRoles;

public record UserRoleAddedEventRequest(UserRoleEventRequest UserRole) : IEventRequest;
