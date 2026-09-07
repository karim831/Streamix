using Domain.Shared;
using Microsoft.AspNetCore.Identity;

namespace Domain.Identity.Users;

public class User : IdentityUser<Guid>, IEntity
{   
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}