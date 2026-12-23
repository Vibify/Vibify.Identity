using Vibify.Common.Domain.Features.Common.Abstractions;

namespace Vibify.Identity.Infrastructure.Features.UserRoles.Models.Options;

public record UserRoleCacheOptions(
	IDictionary<string, TimeSpan> Expirations) : IApplicationOptions
{
	public const string SectionName = "UserRoleCacheConfiguration";
}
