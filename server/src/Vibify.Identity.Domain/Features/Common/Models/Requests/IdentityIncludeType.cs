namespace Vibify.Identity.Domain.Features.Common.Models.Requests;

public enum IdentityIncludeType
{
	None,
	User,
	UserRole,
	RefreshToken,
	ForgotPasswordToken,
	EmailConfirmationToken
}
