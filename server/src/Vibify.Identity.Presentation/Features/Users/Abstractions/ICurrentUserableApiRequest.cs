namespace Vibify.Identity.Presentation.Features.Users.Abstractions;

public interface ICurrentUserableApiRequest
{
	public string CurrentId { get; }
}
