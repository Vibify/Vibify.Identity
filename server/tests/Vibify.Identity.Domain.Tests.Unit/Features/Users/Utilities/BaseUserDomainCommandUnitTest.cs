using Vibify.Common.Domain.Features.Guids.Abstractions;
using Vibify.Common.Domain.Features.Images.Abstractions;
using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Identity.Domain.Features.Common.Extensions;
using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Tests.Features.Users.Utilities;

namespace Vibify.Identity.Domain.Tests.Unit.Features.Users.Utilities;

public abstract class BaseUserDomainCommandUnitTest : BaseUserCommandTest
{
	protected IUserFactory Factory { get; }

	protected IApplicationMapper Mapper { get; }

	protected IGuidProvider GuidProvider { get; }

	protected IImageHandler ImageHandler { get; }

	protected IEventPublisher EventPublisher { get; }

	protected IUserCommandRepository Repository { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IUserNotificationService NotificationService { get; }

	protected IUserIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected IEmailConfirmationTokenFactory EmailConfirmationTokenFactory { get; }

	protected IEmailConfirmationTokenEmailSender EmailConfirmationTokenEmailSender { get; }

	protected IEmailConfirmationTokenCommandRepository EmailConfirmationTokenRepository { get; }

	protected BaseUserDomainCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Factory = UserDomainMockFactory.CreateFactory();
		Mapper = MockFactory.CreateMapper(IdentityDomainReference.Assembly);
		GuidProvider = DomainMockFactory.CreateGuidProvider();
		ImageHandler = MockFactory.CreateImageHandler();
		EventPublisher = DomainMockFactory.CreateEventPublisher();
		Repository = UserDomainMockFactory.CreateCommandRepository();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		NotificationService = UserDomainMockFactory.CreateNotificationService();
		IncludeBuilderFactory = UserDomainMockFactory.CreateIncludeBuilderFactory();
		EmailConfirmationTokenFactory = EmailConfirmationTokenDomainMockFactory.CreateFactory();
		EmailConfirmationTokenEmailSender = EmailConfirmationTokenDomainMockFactory.CreateEmailSender();
		EmailConfirmationTokenRepository = EmailConfirmationTokenDomainMockFactory.CreateCommandRepository();

		PasswordHasher.ClearCalls();
	}
}
