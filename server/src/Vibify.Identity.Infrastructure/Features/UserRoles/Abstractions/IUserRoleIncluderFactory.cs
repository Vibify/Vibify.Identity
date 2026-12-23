namespace Vibify.Identity.Infrastructure.Features.UserRoles.Abstractions;

public interface IUserRoleIncluderFactory
	: IIncluderFactory<IdentityIncludeType, IdentityDestinationType, IdentityIncludeDescriptor, IUserRoleIncluder, UserRole>;
