using Vibify.Identity.Domain.Features.UserRoles.Abstractions;
using Vibify.Identity.Tests.Features.UserRoles.Utilities;

namespace Vibify.Identity.Application.Tests.Unit.Features.UserRoles.Utilities;

public abstract class BaseUserRoleApplicationCommandUnitTest : BaseUserRoleCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IUserRoleCommandService Service { get; }

	protected BaseUserRoleApplicationCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Mapper = MockFactory.CreateMapper(IdentityApplicationReference.Assembly);
		Service = UserRoleApplicationMockFactory.CreateCommandService();

		PasswordHasher.ClearCalls();
	}
}
