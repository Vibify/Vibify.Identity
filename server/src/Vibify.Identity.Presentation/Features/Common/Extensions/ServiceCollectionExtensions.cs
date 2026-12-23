using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Common.Presentation.Features.Common.Extensions;
using Vibify.Common.Presentation.Features.Common.Models;
using Vibify.Common.Presentation.Features.Controllers.Extensions;
using Vibify.Common.Presentation.Features.Emails.Extensions;
using Vibify.Common.Presentation.Features.Exceptions.Extensions;
using Vibify.Identity.Presentation.Features.EmailConfirmationTokens.Extensions;
using Vibify.Identity.Presentation.Features.ForgotPasswordTokens.Extensions;
using Vibify.Identity.Presentation.Features.RefreshTokens.Extensions;
using Vibify.Identity.Presentation.Features.UserRoles.Extensions;
using Vibify.Identity.Presentation.Features.Users.Extensions;

namespace Vibify.Identity.Presentation.Features.Common.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddPresentation(IConfiguration configuration)
		{
			const string RootNamespace = "Vibify.Identity.Presentation";

			serviceCollection
				.AddUserServices()
				.AddUserRoleServices()
				.AddRefreshTokenServices()
				.AddForgotPasswordTokenServices()
				.AddEmailConfirmationTokenServices();

			serviceCollection
				.AddValidatedOptions<MainOptions>(MainOptions.SectionName)
				.AddServicesWithMatchingInterfaces(IdentityPresentationReference.Assembly)
				.AddApiControllers()
				.AddMappers(IdentityPresentationReference.Assembly, CommonPresentationReference.Assembly)
				.AddValidations(IdentityPresentationReference.Assembly, CommonPresentationReference.Assembly)
				.AddAuthorizationPolicies()
				.AddCorsPolicies(configuration)
				.AddRateLimiterPolicies(configuration)
				.AddEmailRenderers(IdentityPresentationReference.Assembly, RootNamespace)
				.AddExceptions();

			serviceCollection.AddEndpointsApiExplorer();

			return serviceCollection;
		}
	}
}
