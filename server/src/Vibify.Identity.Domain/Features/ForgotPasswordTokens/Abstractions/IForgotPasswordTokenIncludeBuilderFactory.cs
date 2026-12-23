using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Helpers;

namespace Vibify.Identity.Domain.Features.ForgotPasswordTokens.Abstractions;

public interface IForgotPasswordTokenIncludeBuilderFactory
{
	public ForgotPasswordTokenIncludeBuilder Create();
}
