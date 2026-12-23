namespace Vibify.Identity.Events.Features.Users;

public sealed record UserDeletedEventRequest(UserEventRequest User) : IEventRequest;
