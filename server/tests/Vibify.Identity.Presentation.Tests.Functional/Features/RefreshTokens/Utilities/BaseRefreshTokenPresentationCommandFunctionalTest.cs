using Vibify.Identity.Presentation.Tests.Features.RefreshTokens.Abstractions;
using Vibify.Identity.Presentation.Tests.Features.RefreshTokens.Extensions;

namespace Vibify.Identity.Presentation.Tests.Functional.Features.RefreshTokens.Utilities;

public abstract class BaseRefreshTokenPresentationCommandFunctionalTest : BaseRefreshTokenWebCommandTest
{
	protected IRefreshTokenApiClient RefreshTokenApiClient { get; }

	protected BaseRefreshTokenPresentationCommandFunctionalTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		RefreshTokenApiClient = webApplicationFactory.CreateRefreshTokenApiClient();
	}
}
