using Vibify.Identity.Presentation.Tests.Features.ForgotPasswordTokens.Utilities;

namespace Vibify.Identity.Presentation.Tests.Features.ForgotPasswordTokens.Assertions;

public static class ForgotPasswordTokenMockAssertions
{

	extension(IApplicationSender sender)
	{
		public async Task ShouldHaveReceivedOneSendAsync(
			AddForgotPasswordTokenApiRequest request,
			CancellationToken cancellationToken)
		{
			await sender.ShouldHaveReceivedOneSendAsync(request.IsAddForgotPasswordTokenCommandRequest(), cancellationToken);
		}
		public async Task ShouldHaveReceivedOneSendAsync(
			VerifyForgotPasswordTokenApiRequest request,
			CancellationToken cancellationToken)
		{
			await sender.ShouldHaveReceivedOneSendAsync(request.IsVerifyForgotPasswordTokenCommandRequest(), cancellationToken);
		}
	}
}
