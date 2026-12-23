using Vibify.Identity.Domain.Features.UserRoles.Models.Responses;

namespace Vibify.Identity.Infrastructure.Tests.Features.UserRoles.Utilities;

public static class UserRoleInfrastructureMatcher
{
	extension(UserRole userRole)
	{
		public UserRoleResponse IsUserRoleResponse(CurrentUserQuery currentUserQuery)
		{
			return Matcher.Is<UserRoleResponse>(p => p.Matches(userRole.Id, currentUserQuery, userRole));
		}
	}
}
