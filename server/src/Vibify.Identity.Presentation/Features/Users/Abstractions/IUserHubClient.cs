using Vibify.Identity.Domain.Features.Users.Models.Requests;

namespace Vibify.Identity.Presentation.Features.Users.Abstractions;

public interface IUserHubClient
{
	public Task Updated(UserUpdatedNotificationRequest request);

	public Task Deleted(UserDeletedNotificationRequest request);
}
