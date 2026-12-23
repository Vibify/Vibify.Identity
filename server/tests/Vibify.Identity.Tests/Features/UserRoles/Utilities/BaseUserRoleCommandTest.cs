namespace Vibify.Identity.Tests.Features.UserRoles.Utilities;

public abstract class BaseUserRoleCommandTest : BaseUserRoleTest
{
	protected BaseUserRoleCommandTest(IPasswordHasher passwordHasher) : base(passwordHasher)
	{
	}
}
