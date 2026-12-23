using Vibify.Common.Tests.Features.DataAttributes.FormFiles.InvalidContentType;

namespace Vibify.Identity.Tests.Features.Users.DataAttributes.ProfileImage;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserProfileImageInvalidContentTypeWithMessageDataAttribute : InvalidContentTypeFormFileWithMessageDataAttribute
{
	public UserProfileImageInvalidContentTypeWithMessageDataAttribute()
		: base(UserConfigurations.ProfileImageContentTypes)
	{
	}
}
