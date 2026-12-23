using Vibify.Identity.Domain.Features.UserRoles.Utilities;

namespace Vibify.Identity.Domain.Features.UserRoles.Exceptions;

public class UserRoleNotFoundException : NotFoundException
{
	public UserRoleNotFoundException(UserRoleId id)
		: base(UserRoleExceptionErrorMessages.GetNotFoundMessage(id))
	{
	}
}
