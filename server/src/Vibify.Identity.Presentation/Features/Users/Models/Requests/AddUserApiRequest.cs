using Vibify.Identity.Presentation.Features.Users.Models.Forms;

namespace Vibify.Identity.Presentation.Features.Users.Models.Requests;

public record AddUserApiRequest(
	[FromForm(Name = "")] AddUserApiForm Form
);
