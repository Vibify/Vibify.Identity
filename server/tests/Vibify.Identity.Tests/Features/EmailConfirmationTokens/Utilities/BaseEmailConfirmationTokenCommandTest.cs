namespace Vibify.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

public abstract class BaseEmailConfirmationTokenCommandTest : BaseEmailConfirmationTokenTest
{
	protected BaseEmailConfirmationTokenCommandTest(IPasswordHasher passwordHasher) : base(passwordHasher)
	{
	}
}
