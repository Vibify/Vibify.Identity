namespace Vibify.Identity.Presentation.Features.Users.Models.Requests;

public record GetCurrentUserByIdApiRequest([UserIdFromClaim] string Id);
