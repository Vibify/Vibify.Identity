using Vibify.Identity.Domain.Features.RefreshTokens.Models.Requests;
using Vibify.Identity.Infrastructure.Tests.Features.RefreshTokens.Assertions;
using Vibify.Identity.Infrastructure.Tests.Integration.Features.RefreshTokens.Utilities;
using Vibify.Identity.Tests.Features.RefreshTokens.Builders;
using Vibify.Identity.Tests.Features.RefreshTokens.DataAttributes.Value;

namespace Vibify.Identity.Infrastructure.Tests.Integration.Features.RefreshTokens.Repositories;

public class GetRefreshTokenByIdCommandRepositoryIntegrationTests : BaseRefreshTokenInfrastructureCommandIntegrationTest
{
	private readonly RefreshTokenInclude _include;

	public GetRefreshTokenByIdCommandRepositoryIntegrationTests(IdentityWebApplicationFactory webApplicationFactory)
		: base(webApplicationFactory)
	{
		_include = IncludeBuilderFactory.Create().WithUser().Build();
	}

	public override async Task InitializeAsync()
	{
		await ServiceScope.SetupGetRefreshTokenByIdAsync(User, RefreshToken, CancellationToken);
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnNull_WhenIdIsInvalid()
	{
		// Arrange
		await ServiceScope.DeleteAsync(RefreshToken, CancellationToken);

		// Act
		var response = await Repository.GetByIdAsync(RefreshTokenId, _include, CancellationToken);

		// Assert
		response.ShouldBeNull();
	}

	[Fact]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenCommandIsValid()
	{
		// Act
		var response = await Repository.GetByIdAsync(RefreshTokenId, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(RefreshTokenId, RefreshToken);
	}

	[Theory]
	[UserIdDifferentCaseData]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenCommandAndIdAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = RefreshTokenIdBuilder.WithId(transformer).Build();

		// Act
		var response = await Repository.GetByIdAsync(id, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(id, RefreshToken);
	}

	[Theory]
	[RefreshTokenValueDifferentCaseData]
	public async Task GetByIdAsync_ShouldReturnResponse_WhenCommandAndValueAreValid(
		IStringTransformer transformer)
	{
		// Arrange
		var id = RefreshTokenIdBuilder.WithValue(transformer).Build();

		// Act
		var response = await Repository.GetByIdAsync(id, _include, CancellationToken);

		// Assert
		response.ShouldSatisfy(id, RefreshToken);
	}
}
