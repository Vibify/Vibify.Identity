using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

using Vibify.Common.Domain.Features.Mappers.Extensions;
using Vibify.Common.Domain.Features.Validations.Extensions;
using Vibify.Common.Infrastructure.Features.AccessTokens.Extensions;
using Vibify.Common.Infrastructure.Features.Caches.Extensions;
using Vibify.Common.Infrastructure.Features.Common.Extensions;
using Vibify.Common.Infrastructure.Features.DateTimes.Extensions;
using Vibify.Common.Infrastructure.Features.Emails.Extensions;
using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Common.Infrastructure.Features.Guids.Extensions;
using Vibify.Common.Infrastructure.Features.Hubs.Extensions;
using Vibify.Common.Infrastructure.Features.Images.Extensions;
using Vibify.Common.Infrastructure.Features.Jsons.Extensions;
using Vibify.Common.Infrastructure.Features.OutboxEvents.Extensions;
using Vibify.Common.Infrastructure.Features.Telemetries.Extensions;
using Vibify.Identity.Domain.Features.Common.Helpers;
using Vibify.Identity.Infrastructure.Features.Common.Helpers;
using Vibify.Identity.Infrastructure.Features.Common.Models.Options;
using Vibify.Identity.Infrastructure.Features.EmailConfirmationTokens.Extensions;
using Vibify.Identity.Infrastructure.Features.ForgotPasswordTokens.Extensions;
using Vibify.Identity.Infrastructure.Features.UserRoles.Extensions;

namespace Vibify.Identity.Infrastructure.Features.Common.Extensions;

public static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddInfrastructure(
			IConfiguration configuration,
			IWebHostEnvironment webHostEnvironment)
		{
			serviceCollection.AddValidatedOptions<AdminOptions>(AdminOptions.SectionName);

			serviceCollection.AddSingleton<IPasswordHasher, PasswordHasher>();

			serviceCollection.AddServicesWithMatchingInterfaces(IdentityInfrastructureReference.Assembly);

			serviceCollection
				.AddUserServices()
				.AddUserRoleServices()
				.AddRefreshTokenServices()
				.AddForgotPasswordTokenServices()
				.AddEmailConfirmationTokenServices();

			serviceCollection
				.AddTelemetries(configuration, webHostEnvironment)
				.AddMappers(IdentityInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddValidations(IdentityInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddEmailSenders(configuration)
				.AddCaches(configuration)
				.AddHubs(configuration)
				.AddDatabases(configuration, IdentityInfrastructureReference.Assembly, CommonInfrastructureReference.Assembly)
				.AddImages(configuration)
				.AddEvents(configuration, riderConfigurator => riderConfigurator.MapUserEventProducer().MapUserRoleEventProducer().MapEmailConfirmationTokenEventProducer().MapForgotPasswordTokenEventProducer(), null, IdentityInfrastructureReference.Assembly)
				.AddOutboxEvents()
				.AddAccessTokens(configuration)
				.AddJsons()
				.AddGuids()
				.AddDateTimes();

			return serviceCollection;
		}
	}
}
