using Vibify.Identity.Presentation.Features.RefreshTokens.Models.Bodies;

namespace Vibify.Identity.Presentation.Features.RefreshTokens.Models.Requests;

public record IssueRefreshTokenApiRequest(
	[FromRoute] string Name,
	[FromBody] IssueRefreshTokenApiBody Body);
