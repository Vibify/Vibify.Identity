using Vibify.Identity.Domain.Features.UserRoles.Abstractions;
using Vibify.Identity.Tests.Features.UserRoles.Utilities;

namespace Vibify.Identity.Domain.Tests.Unit.Features.UserRoles.Utilities;

public abstract class BaseUserRoleDomainQueryUnitTest : BaseUserRoleQueryTest
{
	protected IUserQueryRepository Repository { get; }

	protected IUserRoleQueryRepository RoleRepository { get; }

	protected IUserRoleCollectionResponseFactory CollectionResponseFactory { get; }

	protected BaseUserRoleDomainQueryUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Repository = UserDomainMockFactory.CreateQueryRepository();
		RoleRepository = UserRoleDomainMockFactory.CreateQueryRepository();
		CollectionResponseFactory = UserRoleDomainMockFactory.CreateCollectionResponseFactory();

		PasswordHasher.ClearCalls();
	}
}
