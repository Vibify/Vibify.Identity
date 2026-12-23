using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Common.Tests.Features.Utilities;
using Vibify.Identity.Presentation.Tests.Features.UserRoles.Abstractions;
using Vibify.Identity.Presentation.Tests.Features.UserRoles.Extensions;

namespace Vibify.Identity.Presentation.Tests.Functional.Features.UserRoles.Utilities;

public abstract class BaseUserRolePresentationQueryFunctionalTest : BaseUserRoleWebQueryTest
{
	protected IUserRoleApiClient RoleApiClient { get; }

	protected IBaseAccessTokenGenerator BaseAccessTokenGenerator { get; }

	protected BaseUserRolePresentationQueryFunctionalTest(IdentityWebApplicationFactory webApplicationFactory) : base(webApplicationFactory)
	{
		RoleApiClient = webApplicationFactory.CreateRoleApiClient();
		BaseAccessTokenGenerator = ServiceScope.GetBaseAccessTokenGenerator();
	}
}
