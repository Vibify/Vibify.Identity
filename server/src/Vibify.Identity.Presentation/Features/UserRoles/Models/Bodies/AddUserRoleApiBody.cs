using Vibify.Identity.Presentation.Features.UserRoles.Utilities;

namespace Vibify.Identity.Presentation.Features.UserRoles.Models.Bodies;

public record AddUserRoleApiBody(Role Role = UserRoleDefaultValues.Role);
