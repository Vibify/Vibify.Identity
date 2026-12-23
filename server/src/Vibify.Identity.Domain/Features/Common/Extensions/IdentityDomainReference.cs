using System.Reflection;

namespace Vibify.Identity.Domain.Features.Common.Extensions;

public static class IdentityDomainReference
{
	public static readonly Assembly Assembly = typeof(IdentityDomainReference).Assembly;
}
