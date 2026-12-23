namespace Vibify.Identity.Application.Tests.Features.UserRoles.Builders;

public class GetAllUserRolesQueryRequestBuilderFactory
{
	public GetAllUserRolesQueryRequestBuilder Create(UserRole userRole)
	{
		return new(userRole);
	}
}
