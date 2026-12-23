using Vibify.Identity.Presentation.Features.Users.Controllers.v1;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Extensions;
using Vibify.Identity.Tests.Features.Users.Abstractions;
using Vibify.Identity.Tests.Features.Users.Extensions;

namespace Vibify.Identity.Presentation.Tests.Integration.Features.Users.Utilities;

public abstract class BaseUserPresentationCommandIntegrationTest : BaseUserWebCommandTest
{
	protected UserCommandController Controller { get; }

	protected IUserEventClient EventClient { get; }

	protected IUserNotificationClient NotificationClient { get; }

	protected IEmailConfirmationTokenEventClient EmailConfirmationTokenEventClient { get; }

	protected BaseUserPresentationCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetUserCommandController();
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
