using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Helpers;

namespace Vibify.Identity.Tests.Features.EmailConfirmationTokens.Extensions;

public static class IdentityWebApplicationFactoryExtensions
{
	extension(IdentityWebApplicationFactory webApplicationFactory)
	{
		public IEmailConfirmationTokenEventClient CreateEmailConfirmationTokenEventClient()
		{
			var eventClient = webApplicationFactory.Services.GetEventClient();

			return new EmailConfirmationTokenEventClient(eventClient);
		}
	}
}
