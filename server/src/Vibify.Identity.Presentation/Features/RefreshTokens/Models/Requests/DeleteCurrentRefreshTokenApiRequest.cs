using Vibify.Identity.Presentation.Features.RefreshTokens.Binders.FromCookie;

namespace Vibify.Identity.Presentation.Features.RefreshTokens.Models.Requests;

public record DeleteCurrentRefreshTokenApiRequest(
	[RefreshTokenIdFromCookie] string Id,
	[RefreshTokenValueFromCookie] string Value);
