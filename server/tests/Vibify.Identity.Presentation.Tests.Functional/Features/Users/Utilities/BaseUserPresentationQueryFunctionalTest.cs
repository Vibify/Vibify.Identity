using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;
using Vibify.Identity.Presentation.Tests.Features.Users.Abstractions;
using Vibify.Identity.Presentation.Tests.Features.Users.Extensions;

namespace Vibify.Identity.Presentation.Tests.Functional.Features.Users.Utilities;

public abstract class BaseUserPresentationQueryFunctionalTest : BaseUserWebQueryTest
{
	protected IUserApiClient ApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseUserPresentationQueryFunctionalTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		ApiClient = webApplicationFactory.CreateApiClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
	}
}
