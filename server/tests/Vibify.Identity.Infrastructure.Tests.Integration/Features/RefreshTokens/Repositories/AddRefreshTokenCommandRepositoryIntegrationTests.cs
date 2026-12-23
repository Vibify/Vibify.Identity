using Vibify.Identity.Infrastructure.Tests.Integration.Features.RefreshTokens.Utilities;
using Vibify.Identity.Tests.Features.RefreshTokens.Assertions;

namespace Vibify.Identity.Infrastructure.Tests.Integration.Features.RefreshTokens.Repositories;

public class AddRefreshTokenCommandRepositoryIntegrationTests : BaseRefreshTokenInfrastructureCommandIntegrationTest
{
	public AddRefreshTokenCommandRepositoryIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupAddRefreshTokenAsync(User, CancellationToken);
	}

	[Fact]
	public async Task AddAsync_ShouldAddRefreshToken_WhenCommandIsValid()
	{
		// Act
		await Repository.AddAsync(RefreshToken, CancellationToken);
		var refreshToken = await ServiceScope.GetByIdAsync(RefreshTokenId, CancellationToken);

		// Assert
		refreshToken.ShouldSatisfy(RefreshToken);
	}
}
