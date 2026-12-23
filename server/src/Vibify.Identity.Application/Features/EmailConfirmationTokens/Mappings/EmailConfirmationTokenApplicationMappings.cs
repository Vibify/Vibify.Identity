using Vibify.Identity.Application.Features.EmailConfirmationTokens.Commands.Add;
using Vibify.Identity.Application.Features.EmailConfirmationTokens.Commands.Verify;
using Vibify.Identity.Domain.Features.EmailConfirmationTokens.Models.Requests;

namespace Vibify.Identity.Application.Features.EmailConfirmationTokens.Mappings;

public class EmailConfirmationTokenApplicationMappings : IRegister
{
	public void Register(TypeAdapterConfig config)
	{

		config.NewConfig<AddEmailConfirmationTokenCommandRequest, AddEmailConfirmationTokenCommand>()
			.ConstructUsing(src => new(
									   new(src.Name)));

		config.NewConfig<VerifyEmailConfirmationTokenCommandRequest, VerifyEmailConfirmationTokenCommand>()
			.ConstructUsing(src => new(
									   new(
										   new(src.Id),
										   src.Value)));
	}
}
