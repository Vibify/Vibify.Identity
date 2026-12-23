using Vibify.Identity.Domain.Features.UserRoles.Helpers;

namespace Vibify.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleIncludeBuilderFactory
{
	public UserRoleIncludeBuilder Create();
}
