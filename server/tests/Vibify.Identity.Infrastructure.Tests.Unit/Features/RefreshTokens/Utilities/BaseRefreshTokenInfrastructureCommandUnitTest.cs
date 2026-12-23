using Vibify.Identity.Domain.Features.RefreshTokens.Abstractions;
using Vibify.Identity.Infrastructure.Features.RefreshTokens.Abstractions;
using Vibify.Identity.Infrastructure.Tests.Features.RefreshTokens.Utilities;
using Vibify.Identity.Tests.Features.RefreshTokens.Utilities;

namespace Vibify.Identity.Infrastructure.Tests.Unit.Features.RefreshTokens.Utilities;

public abstract class BaseRefreshTokenInfrastructureCommandUnitTest : BaseRefreshTokenCommandTest
{
	protected IRefreshTokenFluent Fluent { get; }

	protected IRefreshTokenCollection Collection { get; }

	protected IRefreshTokenIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseRefreshTokenInfrastructureCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Fluent = RefreshTokenInfrastructureMockFactory.CreateFluent();
		Collection = RefreshTokenInfrastructureMockFactory.CreateCollection();
		IncludeBuilderFactory = RefreshTokenMockFactory.CreateIncludeBuilderFactory();

		PasswordHasher.ClearCalls();
	}
}
