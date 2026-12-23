using System.IdentityModel.Tokens.Jwt;
using System.Text.Json;

using Vibify.Common.Domain.Features.AccessTokens.Models;
using Vibify.Common.Domain.Features.AccessTokens.Utilities;
using Vibify.Common.Infrastructure.Features.AccessTokens.Abstractions;
using Vibify.Identity.Domain.Features.RefreshTokens.Abstractions;

namespace Vibify.Identity.Infrastructure.Features.RefreshTokens.Helpers;

internal class AccessTokenGenerator : IAccessTokenGenerator
{
	private readonly IBaseAccessTokenGenerator _baseAccessTokenGenerator;

	public AccessTokenGenerator(IBaseAccessTokenGenerator baseAccessTokenGenerator)
	{
		_baseAccessTokenGenerator = baseAccessTokenGenerator;
	}

	public AccessToken Generate(User user)
	{
		var roles = JsonSerializer.Serialize(user.UserRoles.Select(ur => ur.Id.Role.GetName()));

		return _baseAccessTokenGenerator.Generate(
			[new(DefaultClaims.Id, user.Id.Id),
			 new(DefaultClaims.Email, user.Email.Value),
			 new(DefaultClaims.FirstName, user.FirstName),
			 new(DefaultClaims.LastName, user.LastName),
			 new(DefaultClaims.Name, user.Name.Value),
			 new(DefaultClaims.Roles, roles, JsonClaimValueTypes.JsonArray)]);
	}
}
