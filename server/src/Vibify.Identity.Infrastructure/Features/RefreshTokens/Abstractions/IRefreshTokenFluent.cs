using Vibify.Identity.Domain.Features.RefreshTokens.Models.Requests;
using Vibify.Identity.Domain.Features.RefreshTokens.Models.ValueObjects;

namespace Vibify.Identity.Infrastructure.Features.RefreshTokens.Abstractions;

public interface IRefreshTokenFluent : IMongoDbFluent<RefreshToken, RefreshTokenId>
{
	public IRefreshTokenFluent Match(RefreshTokenId filter);
	public IRefreshTokenFluent Match(IEnumerable<RefreshTokenId> filter);
	public IRefreshTokenFluent Include(RefreshTokenInclude include);
}
