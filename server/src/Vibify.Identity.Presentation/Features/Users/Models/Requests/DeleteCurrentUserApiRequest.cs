namespace Vibify.Identity.Presentation.Features.Users.Models.Requests;

public record DeleteCurrentUserApiRequest([UserIdFromClaim] string Id);
