namespace Vibify.Identity.Presentation.Features.Users.Models.Requests;

public record GetUserDetailsByIdApiRequest(
	[FromRoute] string Id,
	[UserIdFromClaim] string CurrentId) : ICurrentUserableApiRequest;
