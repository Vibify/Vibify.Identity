using Vibify.Common.Domain.Features.AccessTokens.Models;

namespace Vibify.Identity.Application.Features.UserRoles.Models;

public record UserRoleQueryResponse(
	string Id,
	Role Role,
	UserQueryResponse? User,
	DateTimeOffset CreatedAtUtc);
