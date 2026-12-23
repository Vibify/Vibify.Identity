using Microsoft.AspNetCore.Http;

namespace Vibify.Identity.Application.Features.Users.Commands.Update;

public record UpdateUserCommandRequest(
	string Id,
	string Email,
	string FirstName,
	string LastName,
	string Name,
	IFormFile? ProfileImage) : ICommandRequest<UpdateUserCommandResponse>;
