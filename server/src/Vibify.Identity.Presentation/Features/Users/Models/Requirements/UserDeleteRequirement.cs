using Vibify.Common.Presentation.Features.Authorizations.Abstractions;

namespace Vibify.Identity.Presentation.Features.Users.Models.Requirements;

public record UserDeleteRequirement(ICollection<Role> AllowedRoles) : IRolesRequirement;
