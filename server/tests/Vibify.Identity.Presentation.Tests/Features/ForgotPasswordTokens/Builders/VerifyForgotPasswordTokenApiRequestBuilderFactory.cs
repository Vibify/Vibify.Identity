using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Models.Entities;

namespace Vibify.Identity.Presentation.Tests.Features.ForgotPasswordTokens.Builders;

public class VerifyForgotPasswordTokenApiRequestBuilderFactory
{
	public VerifyForgotPasswordTokenApiRequestBuilder Create(ForgotPasswordToken forgotPasswordToken)
	{
		return new(forgotPasswordToken);
	}
}
