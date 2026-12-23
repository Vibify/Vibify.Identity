using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Identity.Events.Features.ForgotPasswordTokens;

namespace Vibify.Identity.Infrastructure.Features.ForgotPasswordTokens.Extensions;

public static class ForgotPasswordTokenEventRequestExtensions
{
	extension(ForgotPasswordTokenEventRequest forgotPasswordToken)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(forgotPasswordToken.Value);
		}
	}
}
