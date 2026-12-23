using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Extensions;
using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Extensions;
using Vibify.Identity.Domain.Features.RefreshTokens.Extensions;
using Vibify.Identity.Domain.Features.UserRoles.Extensions;
using Vibify.Identity.Domain.Features.Users.Extensions;

namespace Vibify.Identity.Domain.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddDomain()
		{
			serviceCollection
				.AddUserServices()
				.AddUserRolesServices()
				.AddRefreshTokenServices()
				.AddForgotPasswordTokenServices()
				.AddEmailConfirmationTokenServices();

			serviceCollection
				.AddMappers(IdentityDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddValidations(IdentityDomainReference.Assembly, CommonDomainReference.Assembly)
				.AddServicesWithMatchingInterfaces(IdentityDomainReference.Assembly);

			return serviceCollection;
		}
	}
}
