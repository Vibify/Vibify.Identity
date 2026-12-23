using Vibify.Identity.Domain.Features.UserRoles.Abstractions;
using Vibify.Identity.Tests.Features.UserRoles.Utilities;

namespace Vibify.Identity.Application.Tests.Unit.Features.UserRoles.Utilities;

public abstract class BaseUserRoleApplicationQueryUnitTest : BaseUserRoleQueryTest
{
	protected IApplicationMapper Mapper { get; }

	protected IUserRoleQueryService Service { get; }

	protected BaseUserRoleApplicationQueryUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Mapper = MockFactory.CreateMapper(IdentityApplicationReference.Assembly);
		Service = UserRoleApplicationMockFactory.CreateQueryService();

		PasswordHasher.ClearCalls();
	}
}
