using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Identity.Domain.Features.ForgotPasswordTokens.Models.Options;

public class ForgotPasswordTokenOptionsValidator : AbstractValidator<ForgotPasswordTokenOptions>
{
	public ForgotPasswordTokenOptionsValidator()
	{
		RuleFor(o => o.LifetimeSeconds)
			.NotEmptyWithMessage();
	}
}
