using Vibify.Identity.Domain.Features.Users.Helpers;

namespace Vibify.Identity.Domain.Features.Users.Abstractions;

public interface IUserIncludeBuilderFactory
{
	public UserIncludeBuilder Create();
}
