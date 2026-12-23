using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Infrastructure.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Infrastructure.Tests.Features.ForgotPasswordTokens.Utilities;
using Vibify.Identity.Tests.Features.ForgotPasswordTokens.Utilities;

namespace Vibify.Identity.Infrastructure.Tests.Unit.Features.ForgotPasswordTokens.Utilities;

public abstract class BaseForgotPasswordTokenInfrastructureCommandUnitTest : BaseForgotPasswordTokenCommandTest
{
	protected IForgotPasswordTokenFluent Fluent { get; }

	protected IForgotPasswordTokenCollection Collection { get; }

	protected IForgotPasswordTokenIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseForgotPasswordTokenInfrastructureCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Fluent = ForgotPasswordTokenInfrastructureMockFactory.CreateFluent();
		Collection = ForgotPasswordTokenInfrastructureMockFactory.CreateCollection();
		IncludeBuilderFactory = ForgotPasswordTokenMockFactory.CreateIncludeBuilderFactory();

		PasswordHasher.ClearCalls();
	}
}
