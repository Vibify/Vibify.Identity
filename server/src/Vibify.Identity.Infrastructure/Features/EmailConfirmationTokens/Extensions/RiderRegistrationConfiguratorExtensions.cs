using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Identity.Events.Features.EmailConfirmationTokens;

using MassTransit;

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
