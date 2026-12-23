using Vibify.Identity.Presentation.Features.EmailConfirmationTokens.Controllers.v1;
using Vibify.Identity.Presentation.Tests.Features.EmailConfirmationTokens.Utilities;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Extensions;

namespace Vibify.Identity.Presentation.Tests.Integration.Features.EmailConfirmationTokens.Utilities;

public abstract class BaseEmailConfirmationTokenPresentationCommandIntegrationTest : BaseEmailConfirmationTokenWebCommandTest
{
	protected EmailConfirmationTokenCommandController Controller { get; }

	protected IEmailConfirmationTokenEventClient EventClient { get; }

	protected BaseEmailConfirmationTokenPresentationCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetEmailConfirmationTokenCommandController();
		EventClient = webApplicationFactory.CreateEmailConfirmationTokenEventClient();
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await EventClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await EventClient.StopAsync(CancellationToken);
	}
}
