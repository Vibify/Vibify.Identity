using Vibify.Identity.Domain.Features.UserRoles.Models.Requests;

namespace Vibify.Identity.Presentation.Features.UserRoles.Abstractions;

public interface IUserRoleHubClient
{
	public Task Added(UserRoleAddedNotificationRequest request);

	public Task Deleted(UserRoleDeletedNotificationRequest request);
}
