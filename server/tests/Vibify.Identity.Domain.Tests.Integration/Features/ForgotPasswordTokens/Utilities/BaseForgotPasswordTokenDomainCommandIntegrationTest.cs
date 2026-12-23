using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Domain.Tests.Features.ForgotPasswordTokens.Utilities;
using Vibify.Identity.Tests.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Tests.Features.ForgotPasswordTokens.Extensions;
using Vibify.Identity.Tests.Features.ForgotPasswordTokens.Utilities;

namespace Vibify.Identity.Domain.Tests.Integration.Features.ForgotPasswordTokens.Utilities;

public abstract class BaseForgotPasswordTokenDomainCommandIntegrationTest : BaseForgotPasswordTokenWebCommandTest
{
	protected IForgotPasswordTokenCommandService Service { get; }

	protected IForgotPasswordTokenEventClient ForgotPasswordTokenEventClient { get; }

	protected BaseForgotPasswordTokenDomainCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		Service = ServiceScope.GetForgotPasswordTokenCommandService();
		ForgotPasswordTokenEventClient = webApplicationFactory.CreateForgotPasswordTokenEventClient();
	}

	public override async Task InitializeAsync()
	{
		await base.InitializeAsync();
		await ForgotPasswordTokenEventClient.StartAsync(CancellationToken);
	}

	public override async Task DisposeAsync()
	{
		await ForgotPasswordTokenEventClient.StopAsync(CancellationToken);
	}
}
