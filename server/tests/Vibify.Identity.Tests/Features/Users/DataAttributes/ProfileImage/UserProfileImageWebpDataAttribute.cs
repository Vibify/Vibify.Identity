using Vibify.Common.Tests.Features.DataAttributes.FormFiles.Webp;

namespace Vibify.Identity.Tests.Features.Users.DataAttributes.ProfileImage;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class UserProfileImageWebpDataAttribute : WebpFormFileDataAttribute
{
}
