using Vibify.Identity.Application.Tests.Features.RefreshTokens.Utilities;
using Vibify.Identity.Domain.Features.RefreshTokens.Abstractions;
using Vibify.Identity.Tests.Features.RefreshTokens.Utilities;

namespace Vibify.Identity.Application.Tests.Unit.Features.RefreshTokens.Utilities;

public abstract class BaseRefreshTokenApplicationCommandUnitTest : BaseRefreshTokenCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IRefreshTokenCommandService Service { get; }

	protected BaseRefreshTokenApplicationCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Mapper = MockFactory.CreateMapper(IdentityApplicationReference.Assembly);
		Service = RefreshTokenApplicationMockFactory.CreateCommandService();

		PasswordHasher.ClearCalls();
	}
}
