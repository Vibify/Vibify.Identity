using Vibify.Common.Tests.Features.DataAttributes.RoleCollections.Empty;

namespace Vibify.Identity.Tests.Features.Users.DataAttributes.Roles;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserRolesEmptyDataAttribute : EmptyRoleCollectionDataAttribute
{
}
