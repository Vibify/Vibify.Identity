using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Identity.Domain.Features.RefreshTokens.Models.Options;

public class RefreshTokenOptionsValidator : AbstractValidator<RefreshTokenOptions>
{
	public RefreshTokenOptionsValidator()
	{
		RuleFor(o => o.LifetimeSeconds)
			.NotEmptyWithMessage();
	}
}
