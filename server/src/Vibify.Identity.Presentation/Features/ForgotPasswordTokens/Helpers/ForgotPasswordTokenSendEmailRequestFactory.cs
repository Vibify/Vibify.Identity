using Vibify.Common.Domain.Features.Emails.Models;
using Vibify.Common.Presentation.Features.Common.Models;
using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Models.Entities;
using Vibify.Identity.Presentation.Features.ForgotPasswordTokens.Abstractions;
using Vibify.Identity.Presentation.Features.ForgotPasswordTokens.Utilities;

namespace Vibify.Identity.Presentation.Features.ForgotPasswordTokens.Helpers;

public class ForgotPasswordTokenSendEmailRequestFactory : IForgotPasswordTokenSendEmailRequestFactory
{
	private readonly MainOptions _mainOptions;
	private readonly IForgotPasswordTokenTemplateFactory _templateFactory;

	public ForgotPasswordTokenSendEmailRequestFactory(
		MainOptions mainOptions,
		IForgotPasswordTokenTemplateFactory templateFactory)
	{
		_mainOptions = mainOptions;
		_templateFactory = templateFactory;
	}

	public async Task<SendEmailRequest> GetAsync(ForgotPasswordToken forgotPasswordToken, CancellationToken cancellationToken)
	{
		const string Subject = "Reset your Vibify password";
		const string Format = "{0}/{1}";

		var route = ForgotPasswordTokenRouteFactory.GetDefaultIdVerify(forgotPasswordToken.Id.Id.Id, forgotPasswordToken.Id.Value);
		var link = Format.FormatCurrentCulture(_mainOptions.BaseUrl, route);
		var template = await _templateFactory.GetAddedAsync(new(link), cancellationToken);

		return new(forgotPasswordToken.User!.Email.Value, Subject, template);
	}
}
