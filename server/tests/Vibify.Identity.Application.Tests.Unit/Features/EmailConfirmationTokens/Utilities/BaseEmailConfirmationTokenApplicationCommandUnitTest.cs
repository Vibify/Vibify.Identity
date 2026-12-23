using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

namespace Vibify.Identity.Application.Tests.Unit.Features.EmailConfirmationTokens.Utilities;

public abstract class BaseEmailConfirmationTokenApplicationCommandUnitTest : BaseEmailConfirmationTokenCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IEmailConfirmationTokenCommandService Service { get; }

	protected BaseEmailConfirmationTokenApplicationCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Mapper = MockFactory.CreateMapper(IdentityApplicationReference.Assembly);
		Service = EmailConfirmationTokenApplicationMockFactory.CreateCommandService();

		PasswordHasher.ClearCalls();
	}
}
