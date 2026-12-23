namespace Vibify.Identity.Events.Features.Users;

public record UserUpdatedEventRequest(UserEventRequest User) : IEventRequest;
