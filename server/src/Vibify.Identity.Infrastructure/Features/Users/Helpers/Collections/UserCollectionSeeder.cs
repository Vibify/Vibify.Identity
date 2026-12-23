using Vibify.Common.Application.Features.Requests.Abstractions;
using Vibify.Common.Domain.Features.AccessTokens.Models;
using Vibify.Identity.Application.Features.UserRoles.Commands.Add;
using Vibify.Identity.Application.Features.Users.Commands.Add;
using Vibify.Identity.Domain.Features.Users.Abstractions;
using Vibify.Identity.Infrastructure.Features.Common.Models.Options;

namespace Vibify.Identity.Infrastructure.Features.Users.Helpers.Collections;

internal class UserCollectionSeeder : IMongoDbCollectionSeeder
{
	private readonly AdminOptions _adminOptions;
	private readonly IApplicationSender _sender;
	private readonly IUserCommandRepository _repository;

	public UserCollectionSeeder(
		AdminOptions adminOptions,
		IApplicationSender sender,
		IUserCommandRepository repository)
	{
		_sender = sender;
		_repository = repository;
		_adminOptions = adminOptions;
	}

	public async Task SeedAsync(CancellationToken cancellationToken)
	{
		var nameIsNotUnique = !await _repository.IsNameUniqueAsync(new(_adminOptions.Name), cancellationToken);
		var emailIsNotUnique = !await _repository.IsEmailUniqueAsync(new(_adminOptions.Email), cancellationToken);

		if (nameIsNotUnique || emailIsNotUnique)
		{
			return;
		}

		var addRequest = new AddUserCommandRequest(
			_adminOptions.Name,
			_adminOptions.Email,
			_adminOptions.Password,
			_adminOptions.Password,
			_adminOptions.FirstName,
			_adminOptions.LastName);

		var response = await _sender.SendAsync(addRequest, cancellationToken);

		var addRoleRequest = new AddUserRoleCommandRequest(response.Response.Id, Role.Admin);

		await _sender.SendAsync(addRoleRequest, cancellationToken);
	}
}
