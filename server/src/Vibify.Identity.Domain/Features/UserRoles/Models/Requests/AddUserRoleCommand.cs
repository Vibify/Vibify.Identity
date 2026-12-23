namespace Vibify.Identity.Domain.Features.UserRoles.Models.Requests;

public record AddUserRoleCommand(UserId Id, Role Role);
