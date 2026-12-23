using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Identity.Domain.Features.ForgotPasswordTokens.Models.Options;

public record ForgotPasswordTokenOptions(
	int LifetimeSeconds) : IApplicationOptions
{
	public const string SectionName = "ForgotPasswordTokenConfiguration";
}
