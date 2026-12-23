namespace Vibify.Identity.Presentation.Features.Users.Models.Requests;

public record GetCurrentUserDetailsByIdApiRequest([UserIdFromClaim] string Id);
