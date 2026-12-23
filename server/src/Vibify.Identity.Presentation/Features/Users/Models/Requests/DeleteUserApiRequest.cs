namespace Vibify.Identity.Presentation.Features.Users.Models.Requests;

public record DeleteUserApiRequest(
	[FromRoute] string Id
);
