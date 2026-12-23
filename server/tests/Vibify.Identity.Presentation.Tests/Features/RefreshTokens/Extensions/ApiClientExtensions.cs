using Vibify.Common.Presentation.Tests.Features.Abstractions;
using Vibify.Identity.Presentation.Features.RefreshTokens.Utilities;

namespace Vibify.Identity.Presentation.Tests.Features.RefreshTokens.Extensions;

internal static class ApiClientExtensions
{
	extension(IApiClient apiClient)
	{
		internal RefreshTokenCookieApiResponse? GetRefreshTokenCookieApiResponse(HttpResponseMessage response)
		{
			var id = apiClient.GetCookie(response, RefreshTokenCookieKeys.Id);
			var value = apiClient.GetCookie(response, RefreshTokenCookieKeys.Value);

			if (id.IsEmpty() && value.IsEmpty())
			{
				return null;
			}

			return new(id, value);
		}
	}
}
