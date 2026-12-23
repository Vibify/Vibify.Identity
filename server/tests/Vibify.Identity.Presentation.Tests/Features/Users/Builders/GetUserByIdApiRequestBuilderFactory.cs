namespace Vibify.Identity.Presentation.Tests.Features.Users.Builders;

public class GetUserByIdApiRequestBuilderFactory
{
	public GetUserByIdApiRequestBuilder Create(User user)
	{
		return new(user);
	}
}
