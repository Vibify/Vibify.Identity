using MassTransit;

using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Identity.Events.Features.EmailConfirmationTokens;

namespace Vibify.Identity.Infrastructure.Features.EmailConfirmationTokens.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapEmailConfirmationTokenEventProducer()
		{
			riderConfigurator
				.MapEventProducer<EmailConfirmationTokenAddedEventRequest>(message => message.EmailConfirmationToken.GetKey())
				.MapEventProducer<EmailConfirmationTokenDeletedEventRequest>(message => message.EmailConfirmationToken.GetKey());

			return riderConfigurator;
		}
	}
}
