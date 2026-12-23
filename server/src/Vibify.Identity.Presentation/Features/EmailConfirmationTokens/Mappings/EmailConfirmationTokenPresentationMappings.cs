using Vibify.Identity.Application.Features.EmailConfirmationTokens.Commands.Add;
using Vibify.Identity.Application.Features.EmailConfirmationTokens.Commands.Verify;

namespace Vibify.Identity.Presentation.Features.EmailConfirmationTokens.Mappings;

internal class EmailConfirmationTokenPresentationMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{
		config.NewConfig<AddEmailConfirmationTokenApiRequest, AddEmailConfirmationTokenCommandRequest>()
			.ConstructUsing(src => new(src.Name));

		config.NewConfig<VerifyEmailConfirmationTokenApiRequest, VerifyEmailConfirmationTokenCommandRequest>()
			.ConstructUsing(src => new(
				src.Id,
				src.Value));
	}
}
