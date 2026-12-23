using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

using Vibify.Identity.Presentation.Features.UserRoles.Abstractions;

namespace Vibify.Identity.Presentation.Features.UserRoles.Helpers;

[Authorize]
public class UserRoleHub : Hub<IUserRoleHubClient>;
