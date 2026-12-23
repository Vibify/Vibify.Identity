using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Identity.Events.Features.ForgotPasswordTokens;

using MassTransit;

namespace Vibify.Identity.Infrastructure.Features.ForgotPasswordTokens.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapForgotPasswordTokenEventProducer()
		{
			riderConfigurator
				.MapEventProducer<ForgotPasswordTokenAddedEventRequest>(message => message.ForgotPasswordToken.GetKey())
				.MapEventProducer<ForgotPasswordTokenDeletedEventRequest>(message => message.ForgotPasswordToken.GetKey());

			return riderConfigurator;
		}
	}
}
