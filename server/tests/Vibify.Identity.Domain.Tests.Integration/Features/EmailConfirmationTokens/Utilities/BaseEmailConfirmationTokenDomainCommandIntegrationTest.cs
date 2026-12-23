using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Domain.Tests.Features.EmailConfirmationTokens.Utilities;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Extensions;

namespace Vibify.Identity.Domain.Tests.Integration.Features.EmailConfirmationTokens.Utilities;

public abstract class BaseEmailConfirmationTokenDomainCommandIntegrationTest : BaseEmailConfirmationTokenWebCommandTest
{
	protected IEmailConfirmationTokenCommandService Service { get; }

	protected IEmailConfirmationTokenEventClient EmailConfirmationTokenEventClient { get; }

	protected BaseEmailConfirmationTokenDomainCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetEmailConfirmationTokenCommandService();
		EmailConfirmationTokenEventClient = webApplicationFactory.CreateEmailConfirmationTokenEventClient();
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await EmailConfirmationTokenEventClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await EmailConfirmationTokenEventClient.StopAsync(CancellationToken);
	}
}
