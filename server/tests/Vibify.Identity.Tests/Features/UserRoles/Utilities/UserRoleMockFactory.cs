using Vibify.Identity.Domain.Features.UserRoles.Abstractions;
using Vibify.Identity.Domain.Features.UserRoles.Helpers;

namespace Vibify.Identity.Tests.Features.UserRoles.Utilities;

public static class UserRoleMockFactory
{
	public static IUserRoleIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new UserRoleIncludeBuilderFactory(new UserRoleIncludeDescriptorFactory());
	}
}
