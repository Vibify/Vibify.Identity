using Vibify.Identity.Domain.Features.UserRoles.Utilities;

namespace Vibify.Identity.Domain.Features.UserRoles.Exceptions;

public class UserRolesSortTermNotSupportedException : BadRequestException
{
	public UserRolesSortTermNotSupportedException(UserRolesSortTerm sortTerm)
		: base(UserRoleExceptionErrorMessages.GetSortTermNotSupportedMessage(sortTerm))
	{
	}

	public UserRolesSortTermNotSupportedException(UserRolesSortTerm sortTerm, Exception exception)
		: base(UserRoleExceptionErrorMessages.GetSortTermNotSupportedMessage(sortTerm), exception)
	{
	}
}
