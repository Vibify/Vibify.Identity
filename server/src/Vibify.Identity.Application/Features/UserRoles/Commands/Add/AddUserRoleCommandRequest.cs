using Vibify.Common.Domain.Features.AccessTokens.Models;

namespace Vibify.Identity.Application.Features.UserRoles.Commands.Add;

public record AddUserRoleCommandRequest(
	string Id,
	Role Role) : ICommandRequest<AddUserRoleCommandResponse>;
