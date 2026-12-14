using System.ComponentModel.DataAnnotations;

namespace Library.REST.Models;

public class LoanRequest
{
    [Required]
    public Guid BookId { get; set; }
}
