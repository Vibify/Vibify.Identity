namespace Vibify.Identity.Domain.Features.Common.Models.Requests;

public enum IdentityDestinationType
{
	None,
	User,
	UserRole,
	RefreshToken,
	ForgotPasswordToken,
	EmailConfirmationToken
}
