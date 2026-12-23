using Vibify.Identity.Domain.Features.Users.Abstractions;
using Vibify.Identity.Domain.Tests.Features.Users.Utilities;

namespace Vibify.Identity.Domain.Tests.Integration.Features.Users.Utilities;

public abstract class BaseUserDomainQueryIntegrationTest : BaseUserWebQueryTest
{
	protected IUserQueryService Service { get; }

	protected BaseUserDomainQueryIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetQueryService();
	}
}
