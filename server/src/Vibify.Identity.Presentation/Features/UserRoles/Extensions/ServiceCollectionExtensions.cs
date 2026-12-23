using Vibify.Common.Presentation.Features.Authorizations.Extensions;
using Vibify.Identity.Presentation.Features.UserRoles.Models.Requirements;
using Vibify.Identity.Presentation.Features.UserRoles.Utilities;

namespace Vibify.Identity.Presentation.Features.UserRoles.Extensions;

internal static class ServiceCollectionExtensions
{
	extension(IServiceCollection serviceCollection)
	{
		public IServiceCollection AddUserRoleServices()
		{
			serviceCollection.AddAuthorizationBuilder()
				.AddRequirementPolicy(UserRoleAuthorizationPolicies.Add, new UserRoleAddRequirement([Role.Admin]))
				.AddRequirementPolicy(UserRoleAuthorizationPolicies.Delete, new UserRoleDeleteRequirement([Role.Admin]))
				.AddRequirementPolicy(UserRoleAuthorizationPolicies.GetAll, new UserRoleGetAllRequirement([Role.Admin]));

			return serviceCollection;
		}
	}
}
