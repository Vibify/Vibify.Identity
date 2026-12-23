using Vibify.Identity.Domain.Features.Users.Abstractions;
using Vibify.Identity.Domain.Features.Users.Helpers;

namespace Vibify.Identity.Tests.Features.Users.Utilities;

public static class UserMockFactory
{
	public static IUserIncludeBuilderFactory CreateIncludeBuilderFactory()
	{
		return new UserIncludeBuilderFactory(new UserIncludeDescriptorFactory());
	}
}
