namespace Vibify.Identity.Events.Features.UserRoles;

public record UserRoleEventRequest(
	string Id,
	string Role,
	UserEventRequest User,
	DateTimeOffset CreatedAtUtc);
