using Microsoft.AspNetCore.Identity;

namespace Core.Entities.Identity;

public class User : IdentityUser<Guid>, IEntity
{   
    public required string FirstName { get; set; }
    public required string LastName { get; set; }

    public string FullName => $"{FirstName} {LastName}";
}