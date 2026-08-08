using Microsoft.AspNetCore.Identity;

namespace TeamManagerAPI.Models;

public class AppUser : IdentityUser
{
    public string Name { get; set; } = string.Empty;
}
