using Vibify.Identity.Domain.Features.UserRoles.Abstractions;
using Vibify.Identity.Domain.Tests.Features.UserRoles.Utilities;

namespace Vibify.Identity.Domain.Tests.Integration.Features.UserRoles.Utilities;

public abstract class BaseUserRoleDomainQueryIntegrationTest : BaseUserRoleWebQueryTest
{
	protected IUserRoleQueryService Service { get; }

	protected BaseUserRoleDomainQueryIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetRoleQueryService();
	}
}
