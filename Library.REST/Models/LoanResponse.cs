namespace Library.REST.Models;

public record LoanResponse(int Id, Guid BookId, string Title, DateTime BorrowedAt);
