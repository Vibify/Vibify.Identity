using Vibify.Common.Application.Features.Common.Extensions;
using Vibify.Common.Application.Features.Requests.Extensions;
using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Identity.Application.Features.EmailConfirmationTokens.Extensions;
using Vibify.Identity.Application.Features.ForgotPasswordTokens.Extensions;
using Vibify.Identity.Application.Features.RefreshTokens.Extensions;
using Vibify.Identity.Application.Features.UserRoles.Extensions;

namespace Vibify.Identity.Application.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddApplication()
		{
			serviceCollection
				.AddUserServices()
				.AddUserRoleServices()
				.AddRefreshTokenServices()
				.AddForgotPasswordTokenServices()
				.AddEmailConfirmationTokenServices();

			serviceCollection
				.AddValidations(IdentityApplicationReference.Assembly)
				.AddRequests(IdentityApplicationReference.Assembly)
				.AddMappers(IdentityApplicationReference.Assembly, CommonApplicationReference.Assembly);

			return serviceCollection;
		}
	}
}
