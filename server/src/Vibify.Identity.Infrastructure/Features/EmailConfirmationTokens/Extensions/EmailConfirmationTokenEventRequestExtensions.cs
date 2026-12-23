using Vibify.Common.Infrastructure.Features.Events.Utilities;
using Vibify.Identity.Events.Features.EmailConfirmationTokens;

namespace Vibify.Identity.Infrastructure.Features.EmailConfirmationTokens.Extensions;

public static class EmailConfirmationTokenEventRequestExtensions
{
	extension(EmailConfirmationTokenEventRequest emailConfirmationToken)
	{
		public string GetKey()
		{
			return CommonEventKeySelectorMessages.GetKey(emailConfirmationToken.Value);
		}
	}
}
