using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Infrastructure.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Infrastructure.Tests.Features.EmailConfirmationTokens.Utilities;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

namespace Vibify.Identity.Infrastructure.Tests.Unit.Features.EmailConfirmationTokens.Utilities;

public abstract class BaseEmailConfirmationTokenInfrastructureCommandUnitTest : BaseEmailConfirmationTokenCommandTest
{
	protected IEmailConfirmationTokenFluent Fluent { get; }

	protected IEmailConfirmationTokenCollection Collection { get; }

	protected IEmailConfirmationTokenIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseEmailConfirmationTokenInfrastructureCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Fluent = EmailConfirmationTokenInfrastructureMockFactory.CreateFluent();
		Collection = EmailConfirmationTokenInfrastructureMockFactory.CreateCollection();
		IncludeBuilderFactory = EmailConfirmationTokenMockFactory.CreateIncludeBuilderFactory();

		PasswordHasher.ClearCalls();
	}
}
