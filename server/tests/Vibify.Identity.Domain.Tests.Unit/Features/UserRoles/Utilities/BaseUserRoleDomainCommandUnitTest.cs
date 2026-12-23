using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Identity.Domain.Features.Common.Extensions;
using Vibify.Identity.Domain.Features.UserRoles.Abstractions;
using Vibify.Identity.Tests.Features.UserRoles.Utilities;

namespace Vibify.Identity.Domain.Tests.Unit.Features.UserRoles.Utilities;

public abstract class BaseUserRoleDomainCommandUnitTest : BaseUserRoleCommandTest
{
	protected IUserRoleFactory Factory { get; }

	protected IApplicationMapper Mapper { get; }

	protected IEventPublisher EventPublisher { get; }

	protected IUserCommandRepository Repository { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IUserRoleCommandRepository RoleRepository { get; }

	protected IUserRoleNotificationService NotificationService { get; }

	protected IUserRoleIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected BaseUserRoleDomainCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Factory = UserRoleDomainMockFactory.CreateFactory();
		Mapper = MockFactory.CreateMapper(IdentityDomainReference.Assembly);
		EventPublisher = DomainMockFactory.CreateEventPublisher();
		Repository = UserDomainMockFactory.CreateCommandRepository();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		RoleRepository = UserRoleDomainMockFactory.CreateCommandRepository();
		NotificationService = UserRoleDomainMockFactory.CreateNotificationService();
		IncludeBuilderFactory = UserRoleDomainMockFactory.CreateIncludeBuilderFactory();

		PasswordHasher.ClearCalls();
	}
}
