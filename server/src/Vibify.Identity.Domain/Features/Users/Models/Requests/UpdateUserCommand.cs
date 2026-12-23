using Microsoft.AspNetCore.Http;

namespace Vibify.Identity.Domain.Features.Users.Models.Requests;

public record UpdateUserCommand(
	UserId Id,
	Email Email,
	string FirstName,
	string LastName,
	Name Name,
	IFormFile? ProfileImage);
