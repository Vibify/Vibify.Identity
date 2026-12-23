using Vibify.Common.Infrastructure.Features.Events.Extensions;
using Vibify.Identity.Events.Features.UserRoles;

using MassTransit;

namespace Vibify.Identity.Infrastructure.Features.UserRoles.Extensions;

internal static class RiderRegistrationConfiguratorExtensions
{
	extension(IRiderRegistrationConfigurator riderConfigurator)
	{
		public IRiderRegistrationConfigurator MapUserRoleEventProducer()
		{
			riderConfigurator
				.MapEventProducer<UserRoleAddedEventRequest>(message => message.UserRole.GetKey())
				.MapEventProducer<UserRoleDeletedEventRequest>(message => message.UserRole.GetKey());

			return riderConfigurator;
		}
	}
}
