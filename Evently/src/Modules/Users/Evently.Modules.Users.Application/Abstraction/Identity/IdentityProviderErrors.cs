using Evently.Common.Domain;

namespace Evently.Modules.Users.Application.Abstraction.Identity;

public static class IdentityProviderErrors
{
    public static readonly Error EmailIsNotUnique =
        Error.Conflict("Identity.EmailIsNotUnique", "The specific email is not unique.");
}