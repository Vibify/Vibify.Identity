using Vibify.Identity.Infrastructure.Features.RefreshTokens.Helpers.Repositories;
using Vibify.Identity.Infrastructure.Tests.Features.RefreshTokens.Assertions;
using Vibify.Identity.Infrastructure.Tests.Unit.Features.RefreshTokens.Utilities;

namespace Vibify.Identity.Infrastructure.Tests.Unit.Features.RefreshTokens.Repositories;

public class UpdateRefreshTokenCommandRepositoryUnitTests : BaseRefreshTokenInfrastructureCommandUnitTest
{
	private readonly RefreshTokenCommandRepository _repository;

	public UpdateRefreshTokenCommandRepositoryUnitTests()
	{
		_repository = new(Collection, IncludeBuilderFactory);
	}

	[Fact]
	public async Task UpdateAsync_ShouldCallTheCollectionUpdateAsync_WhenCommandIsValid()
	{
		// Act
		await _repository.UpdateAsync(RefreshToken, CancellationToken);

		// Assert
		await Collection.ShouldHaveReceivedOneUpdateAsync(RefreshToken, CancellationToken);
	}
}
