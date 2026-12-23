namespace Vibify.Identity.Infrastructure.Features.UserRoles.Abstractions;

public interface IUserRoleResponseFluentFactory
{
	public IUserRoleResponseFluent Create(IAggregateFluent<UserRoleResponse> fluent);
}
