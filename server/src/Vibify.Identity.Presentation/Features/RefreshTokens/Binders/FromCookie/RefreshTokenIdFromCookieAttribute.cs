using Vibify.Common.Presentation.Features.Controllers.Helpers.FromCookie;
using Vibify.Identity.Presentation.Features.RefreshTokens.Utilities;

namespace Vibify.Identity.Presentation.Features.RefreshTokens.Binders.FromCookie;

[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property, AllowMultiple = false)]
public sealed class RefreshTokenIdFromCookieAttribute : FromCookieAttribute
{
	public RefreshTokenIdFromCookieAttribute() : base(RefreshTokenCookieKeys.Id)
	{
	}
}
