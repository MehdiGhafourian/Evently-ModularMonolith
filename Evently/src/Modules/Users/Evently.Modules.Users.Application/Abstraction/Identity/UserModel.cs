namespace Evently.Modules.Users.Application.Abstraction.Identity;

public sealed record UserModel(string Email, string Password, string FirstName, string LastName);