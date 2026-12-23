using Vibify.Common.Domain.Features.Guids.Abstractions;
using Vibify.Common.Domain.Features.Mappers.Abstractions;
using Vibify.Common.Events.Features.Events.Abstractions;
using Vibify.Identity.Domain.Features.Common.Extensions;
using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Models.Options;
using Vibify.Identity.Tests.Features.EmailConfirmationTokens.Utilities;

namespace Vibify.Identity.Domain.Tests.Unit.Features.EmailConfirmationTokens.Utilities;

public abstract class BaseEmailConfirmationTokenDomainCommandUnitTest : BaseEmailConfirmationTokenCommandTest
{
	protected IApplicationMapper Mapper { get; }

	protected IGuidProvider GuidProvider { get; }

	protected IEventPublisher EventPublisher { get; }

	protected IUserCommandRepository Repository { get; }

	protected IDateTimeProvider DateTimeProvider { get; }

	protected IEmailConfirmationTokenFactory Factory { get; }

	protected IUserIncludeBuilderFactory IncludeBuilderFactory { get; }

	protected IEmailConfirmationTokenEmailSender EmailSender { get; }

	protected EmailConfirmationTokenOptions EmailConfirmationTokenOptions { get; }

	protected IEmailConfirmationTokenCommandRepository EmailConfirmationTokenRepository { get; }

	protected BaseEmailConfirmationTokenDomainCommandUnitTest() : base(IdentityMockFactory.CreatePasswordHasher())
	{
		Mapper = MockFactory.CreateMapper(IdentityDomainReference.Assembly);
		GuidProvider = DomainMockFactory.CreateGuidProvider();
		EventPublisher = DomainMockFactory.CreateEventPublisher();
		Repository = UserDomainMockFactory.CreateCommandRepository();
		DateTimeProvider = DomainMockFactory.CreateDateTimeProvider();
		Factory = EmailConfirmationTokenDomainMockFactory.CreateFactory();
		IncludeBuilderFactory = UserDomainMockFactory.CreateIncludeBuilderFactory();
		EmailSender = EmailConfirmationTokenDomainMockFactory.CreateEmailSender();
		EmailConfirmationTokenOptions = EmailConfirmationTokenDomainMockFactory.CreateOptions();
		EmailConfirmationTokenRepository = EmailConfirmationTokenDomainMockFactory.CreateCommandRepository();

		PasswordHasher.ClearCalls();
	}
}
