using Vibify.Identity.Domain.Features.UserRoles.Utilities;

namespace Vibify.Identity.Domain.Features.UserRoles.Exceptions;

public class UserRoleAlreadyExistsException : ConflictException
{
	public UserRoleAlreadyExistsException(UserRoleId id)
		: base(UserRoleExceptionErrorMessages.GetAlreadyExistsMessage(id))
	{
	}
}
