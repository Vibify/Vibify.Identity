using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Models.Requests;
using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Models.ValueObjects;

namespace Vibify.Identity.Infrastructure.Features.EmailConfirmationTokens.Abstractions;

public interface IEmailConfirmationTokenFluent : IMongoDbFluent<EmailConfirmationToken, EmailConfirmationTokenId>
{
	public IEmailConfirmationTokenFluent Match(EmailConfirmationTokenId filter);
	public IEmailConfirmationTokenFluent Match(IEnumerable<EmailConfirmationTokenId> filter);
	public IEmailConfirmationTokenFluent Include(EmailConfirmationTokenInclude include);
}
