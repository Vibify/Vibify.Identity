using Vibify.Common.Infrastructure.Features.Databases.Helpers;
using Vibify.Identity.Domain.Features.UserRoles.Helpers;

namespace Vibify.Identity.Domain.Tests.Features.UserRoles.Utilities;

public static class UserRoleDomainMockFactory
{
	public static IUserRoleFactory CreateFactory()
	{
		return Mocker.Mock<IUserRoleFactory>();
	}

	public static IUserRoleCommandRepository CreateCommandRepository()
	{
		return Mocker.Mock<IUserRoleCommandRepository>();
	}

	public static IUserRoleQueryRepository CreateQueryRepository()
	{
		return Mocker.Mock<IUserRoleQueryRepository>();
	}

	public static IUserRoleCollectionResponseFactory CreateCollectionResponseFactory()
	{
		return new UserRoleCollectionResponseFactory(new Paginator());
	}

	public static IUserRoleIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new UserRoleIncludeBuilderFactory(new UserRoleIncludeDescriptorFactory());
	}

	public static IUserRoleNotificationService CreateNotificationService()
	{
		return Mocker.Mock<IUserRoleNotificationService>();
	}
}
