namespace Vibify.Identity.Domain.Features.UserRoles.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddUserRolesServices()
		{
			return serviceCollection;
		}
	}
}
