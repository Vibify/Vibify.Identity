using Vibify.Common.Infrastructure.Features.Databases.Helpers;
using Vibify.Identity.Application.Features.Users.Abstractions;
using Vibify.Identity.Application.Tests.Features.UserRoles.Utilities;
using Vibify.Identity.Domain.Features.UserRoles.Models.Responses;
using Vibify.Identity.Domain.Features.UserRoles.Models.ValueObjects;

namespace Vibify.Identity.Application.Tests.Features.UserRoles.Utilities;

public static class UserRoleMapper
{
	extension(UserRole userRole)
	{
		public UserRoleId ToResponse(
			AddUserRoleCommandRequest request)
		{
			return userRole.ToId();
		}
	}

	extension(ICollection<UserRole> userRoles)
	{
		internal UserRoleCollectionResponse ToFullResponse<TRequest>(
			 TRequest request,
			 User user,
			 Func<TRequest, UserRole, bool> filter,
			 Func<TRequest, UserRole, UserRoleResponse> transform)
		where TRequest : ICurrentUserableQueryRequest, IPaginatableQueryRequest
		{
			var paginator = new Paginator();
			var totalCount = userRoles.Count(userRole => filter(request, userRole));

			return new(user.ToFullResponse(),
					   userRoles.Filter(request, userRole => filter(request, userRole), userRole => transform(request, userRole)),
					   request.Page,
					   request.PageSize,
					   totalCount,
					   paginator.HasNextPage(request.Page, request.PageSize, totalCount),
					   paginator.HasPreviousPage(request.Page));
		}

		internal UserRoleCollectionResponse ToResponseWithoutUser<TRequest>(
			 TRequest request,
			 Func<TRequest, UserRole, bool> filter,
			 Func<TRequest, UserRole, UserRoleResponse> transform)
		where TRequest : ICurrentUserableQueryRequest, IPaginatableQueryRequest
		{
			var paginator = new Paginator();
			var totalCount = userRoles.Count(userRole => filter(request, userRole));

			return new(null,
					   userRoles.Filter(request, userRole => filter(request, userRole), userRole => transform(request, userRole)),
					   request.Page,
					   request.PageSize,
					   totalCount,
					   paginator.HasNextPage(request.Page, request.PageSize, totalCount),
					   paginator.HasPreviousPage(request.Page));
		}

		public UserRoleCollectionResponse ToResponse(
			GetAllUserRolesQueryRequest request,
			User user)
		{
			return userRoles.ToFullResponse(
				request,
				user,
				(request, userRole) => userRole.MatchesFilter(request),
				(request, userRole) => userRole.ToResponseWithoutUser());
		}
	}
}
