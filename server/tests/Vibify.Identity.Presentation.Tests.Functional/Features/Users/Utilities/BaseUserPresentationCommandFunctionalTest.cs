using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;
using Vibify.Identity.Presentation.Tests.Features.Users.Abstractions;
using Vibify.Identity.Presentation.Tests.Features.Users.Extensions;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Extensions;
using Vibify.Identity.Tests.Features.Users.Abstractions;
using Vibify.Identity.Tests.Features.Users.Extensions;

namespace Vibify.Identity.Presentation.Tests.Functional.Features.Users.Utilities;

public abstract class BaseUserPresentationCommandFunctionalTest : BaseUserWebCommandTest
{
	protected IUserApiClient ApiClient { get; }

	protected IUserEventClient EventClient { get; }

	protected IUserNotificationClient NotificationClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected IEmailConfirmationTokenEventClient EmailConfirmationTokenEventClient { get; }

	protected BaseUserPresentationCommandFunctionalTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		ApiClient = webApplicationFactory.CreateApiClient();
		EventClient = webApplicationFactory.CreateEventClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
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
