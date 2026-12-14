using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Models;

public class AppUser : IdentityUser
{
    public string DisplayName { get; set; } = string.Empty;
    public int? MemberId { get; set; }
    public MemberModel? Member { get; set; }
}
