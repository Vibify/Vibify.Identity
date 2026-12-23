using Vibify.Identity.Domain.Features.UserRoles.Abstractions;

namespace Vibify.Identity.Application.Tests.Features.UserRoles.Utilities;

public static class UserRoleApplicationMockFactory
{
	public static IUserRoleCommandService CreateCommandService()
	{
		return Mocker.Mock<IUserRoleCommandService>();
	}

	public static IUserRoleQueryService CreateQueryService()
	{
		return Mocker.Mock<IUserRoleQueryService>();
	}
}
