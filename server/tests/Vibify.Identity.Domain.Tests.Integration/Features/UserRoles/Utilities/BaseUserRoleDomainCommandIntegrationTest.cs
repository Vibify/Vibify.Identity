using Vibify.Identity.Domain.Features.UserRoles.Abstractions;
using Vibify.Identity.Domain.Tests.Features.UserRoles.Utilities;
using Vibify.Identity.Tests.Features.UserRoles.Abstractions;
using Vibify.Identity.Tests.Features.UserRoles.Extensions;

namespace Vibify.Identity.Domain.Tests.Integration.Features.UserRoles.Utilities;

public abstract class BaseUserRoleDomainCommandIntegrationTest : BaseUserRoleWebCommandTest
{
	protected IUserRoleCommandService Service { get; }

	protected IUserRoleEventClient RoleEventClient { get; }

	protected IUserRoleNotificationClient RoleNotificationClient { get; }

	protected BaseUserRoleDomainCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetRoleCommandService();
		RoleEventClient = webApplicationFactory.CreateRoleEventClient();
		RoleNotificationClient = webApplicationFactory.CreateRoleNotificationClient(UserId);
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await RoleEventClient.StartAsync(CancellationToken);
		await RoleNotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await RoleEventClient.StopAsync(CancellationToken);
		await RoleNotificationClient.StopAsync(CancellationToken);
	}
}
