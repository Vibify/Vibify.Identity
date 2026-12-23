namespace Vibify.Identity.Tests.Features.EmailConfirmationTokens.DataAttributes.Value;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class EmailConfirmationTokenValueEmptyWithMessageDataAttribute : EmptyStringWithMessageDataAttribute;
