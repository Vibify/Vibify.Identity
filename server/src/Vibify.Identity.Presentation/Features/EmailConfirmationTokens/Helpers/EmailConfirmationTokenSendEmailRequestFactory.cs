using Vibify.Common.Domain.Features.Emails.Models;
using Vibify.Common.Presentation.Features.Common.Models;
using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Models.Entities;
using Vibify.Identity.Presentation.Features.EmailConfirmationTokens.Abstractions;
using Vibify.Identity.Presentation.Features.EmailConfirmationTokens.Utilities;

namespace Vibify.Identity.Presentation.Features.EmailConfirmationTokens.Helpers;

public class EmailConfirmationTokenSendEmailRequestFactory : IEmailConfirmationTokenSendEmailRequestFactory
{
	private readonly MainOptions _mainOptions;
	private readonly IEmailConfirmationTokenTemplateFactory _templateFactory;

	public EmailConfirmationTokenSendEmailRequestFactory(
		MainOptions mainOptions,
		IEmailConfirmationTokenTemplateFactory templateFactory)
	{
		_mainOptions = mainOptions;
		_templateFactory = templateFactory;
	}

	public async Task<SendEmailRequest> GetAsync(EmailConfirmationToken emailConfirmationToken, CancellationToken cancellationToken)
	{
		const string Subject = "Verify your Vibify account";
		const string Format = "{0}/{1}";

		var route = EmailConfirmationTokenRouteFactory.GetDefaultIdVerify(emailConfirmationToken.Id.Id.Id, emailConfirmationToken.Id.Value);
		var link = Format.FormatCurrentCulture(_mainOptions.BaseUrl, route);
		var template = await _templateFactory.GetAddedAsync(new(link), cancellationToken);

		return new(emailConfirmationToken.User!.Email.Value, Subject, template);
	}
}
