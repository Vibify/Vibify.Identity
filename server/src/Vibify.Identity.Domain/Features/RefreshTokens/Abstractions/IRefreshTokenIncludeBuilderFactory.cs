using Vibify.Identity.Domain.Features.RefreshTokens.Helpers;

namespace Vibify.Identity.Domain.Features.RefreshTokens.Abstractions;

public interface IRefreshTokenIncludeBuilderFactory
{
	public RefreshTokenIncludeBuilder Create();
}
