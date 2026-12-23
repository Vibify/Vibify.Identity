using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Identity.Infrastructure.Features.UserRoles.Models.Options;

public class UserRoleCacheOptionsValidator : AbstractValidator<UserRoleCacheOptions>
{
	public UserRoleCacheOptionsValidator()
	{
		RuleFor(o => o.Expirations)
			.NotEmptyWithMessage();
	}
}
