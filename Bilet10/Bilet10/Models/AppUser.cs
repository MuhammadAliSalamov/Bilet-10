using Microsoft.AspNetCore.Identity;

namespace Bilet10.Models;

public class AppUser : IdentityUser
{
    public string Name { get; set; }
    public string Surname { get; set; }
}
