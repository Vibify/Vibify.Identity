using Vibify.Identity.Domain.Features.Users.Abstractions;
using Vibify.Identity.Domain.Tests.Features.Users.Utilities;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Extensions;
using Vibify.Identity.Tests.Features.Users.Abstractions;
using Vibify.Identity.Tests.Features.Users.Extensions;

namespace Vibify.Identity.Domain.Tests.Integration.Features.Users.Utilities;

public abstract class BaseUserDomainCommandIntegrationTest : BaseUserWebCommandTest
{
	protected IUserCommandService Service { get; }

	protected IUserEventClient EventClient { get; }

	protected IUserNotificationClient NotificationClient { get; }

	protected IEmailConfirmationTokenEventClient EmailConfirmationTokenEventClient { get; }

	protected BaseUserDomainCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetCommandService();
		EventClient = webApplicationFactory.CreateEventClient();
		NotificationClient = webApplicationFactory.CreateNotificationClient(UserId);
		EmailConfirmationTokenEventClient = webApplicationFactory.CreateEmailConfirmationTokenEventClient();
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await EventClient.StartAsync(CancellationToken);
		await NotificationClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await EventClient.StopAsync(CancellationToken);
		await NotificationClient.StopAsync(CancellationToken);
	}
}
