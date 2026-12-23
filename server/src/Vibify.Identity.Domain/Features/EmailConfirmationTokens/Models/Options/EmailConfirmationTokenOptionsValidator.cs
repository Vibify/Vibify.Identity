using FluentValidation;

using Vibify.Common.Domain.Features.Validations.Extensions;

namespace Vibify.Identity.Domain.Features.EmailConfirmationTokens.Models.Options;

public class EmailConfirmationTokenOptionsValidator : AbstractValidator<EmailConfirmationTokenOptions>
{
	public EmailConfirmationTokenOptionsValidator()
	{
		RuleFor(o => o.LifetimeSeconds)
			.NotEmptyWithMessage();
	}
}
