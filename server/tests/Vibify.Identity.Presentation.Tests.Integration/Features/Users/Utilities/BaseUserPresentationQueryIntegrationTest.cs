using Vibify.Identity.Presentation.Features.Users.Controllers.v1;

namespace Vibify.Identity.Presentation.Tests.Integration.Features.Users.Utilities;

public abstract class BaseUserPresentationQueryIntegrationTest : BaseUserWebQueryTest
{
	protected UserQueryController Controller { get; }

	protected BaseUserPresentationQueryIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetUserQueryController();
	}
}
