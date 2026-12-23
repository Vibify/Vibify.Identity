namespace Vibify.Identity.Domain.Features.UserRoles.Abstractions;

public interface IUserRoleFactory
{
	public UserRole Create(UserId id, Role role);
}
