using Vibify.Common.Tests.Features.DataAttributes.FormFiles.Null;

namespace Vibify.Identity.Tests.Features.Users.DataAttributes.ProfileImage;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserProfileImageNullDataAttribute : NullFormFileDataAttribute
{
}
