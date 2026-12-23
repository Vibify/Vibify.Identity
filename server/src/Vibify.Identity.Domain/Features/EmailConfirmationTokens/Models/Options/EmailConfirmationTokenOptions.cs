using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Identity.Domain.Features.EmailConfirmationTokens.Models.Options;

public record EmailConfirmationTokenOptions(
	int LifetimeSeconds) : IApplicationOptions
{
	public const string SectionName = "EmailConfirmationTokenConfiguration";
}
