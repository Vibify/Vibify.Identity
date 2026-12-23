using Vibify.Common.Presentation.Features.Authorizations.Abstractions;

namespace Vibify.Identity.Presentation.Features.UserRoles.Models.Requirements;

public record UserRoleGetAllRequirement(ICollection<Role> AllowedRoles) : IRolesRequirement;
