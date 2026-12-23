using Vibify.Identity.Domain.Features.UserRoles.Abstractions;

namespace Vibify.Identity.Infrastructure.Tests.Integration.Features.UserRoles.Utilities;

public abstract class BaseUserRoleInfrastructureCommandIntegrationTest : BaseUserRoleWebCommandTest
{
	protected IUserRoleCommandRepository Repository { get; }

	protected IUserRoleIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseUserRoleInfrastructureCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Repository = ServiceScope.GetRoleCommandRepository();
		IncludeBuilderFactory = ServiceScope.GetRoleIncludeBuilderFactory();
	}
}
