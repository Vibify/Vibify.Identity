using Vibify.Identity.Domain.Features.Users.Abstractions;
using Vibify.Identity.Infrastructure.Features.Users.Abstractions;
using Vibify.Identity.Tests.Features.Users.Utilities;

namespace Vibify.Identity.Infrastructure.Tests.Unit.Features.Users.Utilities;

public abstract class BaseUserInfrastructureCommandUnitTest : BaseUserCommandTest
{
	protected IUserFluent Fluent { get; }

	protected IUserCollection Collection { get; }

	protected IUserCacheHandler CacheHandler { get; }

	protected IUserIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseUserInfrastructureCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Fluent = UserInfrastructureMockFactory.CreateFluent();
		Collection = UserInfrastructureMockFactory.CreateCollection();
		CacheHandler = UserInfrastructureMockFactory.CreateCacheHandler();
		IncludeBuilderFactory = UserMockFactory.CreateIncludeBuilderFactory();

		PasswordHasher.ClearCalls();
	}
}
