using Vibify.Identity.Domain.Features.Users.Abstractions;
using Vibify.Identity.Tests.Features.Users.Utilities;

namespace Vibify.Identity.Application.Tests.Unit.Features.Users.Utilities;

public abstract class BaseUserApplicationCommandUnitTest : BaseUserCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IUserCommandService Service { get; }

	protected BaseUserApplicationCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Mapper = MockFactory.CreateMapper(IdentityApplicationReference.Assembly);
		Service = UserApplicationMockFactory.CreateCommandService();

		PasswordHasher.ClearCalls();
	}
}
