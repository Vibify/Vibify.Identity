using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Models.Requests;
using Vibify.Identity.Domain.Features.ForgotPasswordTokens.Models.ValueObjects;

namespace Vibify.Identity.Infrastructure.Features.ForgotPasswordTokens.Abstractions;

public interface IForgotPasswordTokenFluent : IMongoDbFluent<ForgotPasswordToken, ForgotPasswordTokenId>
{
	public IForgotPasswordTokenFluent Match(ForgotPasswordTokenId filter);
	public IForgotPasswordTokenFluent Match(IEnumerable<ForgotPasswordTokenId> filter);
	public IForgotPasswordTokenFluent Include(ForgotPasswordTokenInclude include);
}
