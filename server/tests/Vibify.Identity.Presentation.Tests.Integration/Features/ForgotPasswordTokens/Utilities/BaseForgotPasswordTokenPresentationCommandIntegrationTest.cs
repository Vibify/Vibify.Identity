using Vibify.Identity.Presentation.Features.ForgotPasswordTokens.Controllers.v1;
using Vibify.Identity.Presentation.Tests.Features.ForgotPasswordTokens.Utilities;
using Vibify.Identity.Tests.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Tests.Features.ForgotPasswordTokens.Extensions;

namespace Vibify.Identity.Presentation.Tests.Integration.Features.ForgotPasswordTokens.Utilities;

public abstract class BaseForgotPasswordTokenPresentationCommandIntegrationTest : BaseForgotPasswordTokenWebCommandTest
{
	protected ForgotPasswordTokenCommandController Controller { get; }

	protected IForgotPasswordTokenEventClient EventClient { get; }

	protected BaseForgotPasswordTokenPresentationCommandIntegrationTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		Controller = ServiceScope.GetForgotPasswordTokenCommandController();
		EventClient = webApplicationFactory.CreateForgotPasswordTokenEventClient();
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
