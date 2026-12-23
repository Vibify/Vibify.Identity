namespace Vibify.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

public abstract class BaseEmailConfirmationTokenWebQueryTest : BaseEmailConfirmationTokenWebTest
{
	protected BaseEmailConfirmationTokenWebQueryTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}
}
