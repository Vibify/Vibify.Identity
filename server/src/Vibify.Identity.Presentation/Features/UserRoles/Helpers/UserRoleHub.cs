using Vibify.Identity.Presentation.Features.UserRoles.Abstractions;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Vibify.Identity.Presentation.Features.UserRoles.Helpers;

[Authorize]
public class UserRoleHub : Hub<IUserRoleHubClient>;
