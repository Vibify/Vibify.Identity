using Vibify.Identity.Presentation.Features.UserRoles.Utilities;

namespace Vibify.Identity.Presentation.Features.UserRoles.Models.Requests;

public record DeleteUserRoleApiRequest(
	[FromRoute] string Id,
	[FromRoute] Role Role = UserRoleDefaultValues.Role);
