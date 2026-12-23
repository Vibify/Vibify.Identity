using Vibify.Identity.Domain.Features.RefreshTokens.Abstractions;
using Vibify.Identity.Domain.Tests.Features.RefreshTokens.Utilities;
using Vibify.Identity.Tests.Features.RefreshTokens.Utilities;

namespace Vibify.Identity.Domain.Tests.Integration.Features.RefreshTokens.Utilities;

public abstract class BaseRefreshTokenDomainCommandIntegrationTest : BaseRefreshTokenWebCommandTest
{
	protected IRefreshTokenCommandService Service { get; }

	protected BaseRefreshTokenDomainCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetRefreshTokenCommandService();
	}
}
