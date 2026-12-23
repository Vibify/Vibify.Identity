using Vibify.Identity.Presentation.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Presentation.Features.ForgotPasswordTokens.Helpers;

namespace Vibify.Identity.Presentation.Features.ForgotPasswordTokens.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddForgotPasswordTokenServices()
		{
			serviceCollection.AddScoped<IForgotPasswordTokenTemplateFactory, ForgotPasswordTokenTemplateFactory>();

			return serviceCollection;
		}
	}
}
