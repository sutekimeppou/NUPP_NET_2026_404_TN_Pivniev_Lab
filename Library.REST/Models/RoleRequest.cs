using System.ComponentModel.DataAnnotations;

namespace Library.REST.Models;

public class RoleRequest
{
    [Required, RegularExpression("^(Reader|Librarian|Admin)$")]
    public string Role { get; set; } = string.Empty;
}
