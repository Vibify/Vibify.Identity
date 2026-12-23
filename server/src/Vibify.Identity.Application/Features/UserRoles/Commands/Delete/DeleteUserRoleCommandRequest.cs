using Vibify.Common.Domain.Features.AccessTokens.Models;

namespace Vibify.Identity.Application.Features.UserRoles.Commands.Delete;

public record DeleteUserRoleCommandRequest(string Id, Role Role) : ICommandRequest;
