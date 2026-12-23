using Microsoft.Net.Http.Headers;

namespace Vibify.Identity.Presentation.Tests.Features.RefreshTokens.Models;

public record RefreshTokenCookieApiResponse(SetCookieHeaderValue IdCookie, SetCookieHeaderValue ValueCookie);
