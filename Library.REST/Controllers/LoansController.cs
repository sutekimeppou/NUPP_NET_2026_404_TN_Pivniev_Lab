using Library.Infrastructure;
using Library.Infrastructure.Models;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Library.REST.Controllers;

[ApiController]
[Authorize(Roles = "Reader,Librarian,Admin")]
[Route("api/loans")]
public class LoansController(LibraryContext context, UserManager<AppUser> users) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<LoanResponse>> Create(LoanRequest request)
    {
        BookModel? book = await context.Books.SingleOrDefaultAsync(x => x.PublicId == request.BookId);
        if (book is null) return NotFound();
        AppUser? user = await users.GetUserAsync(User);
        if (user is null) return Unauthorized();
        await context.Entry(user).Reference(x => x.Member).LoadAsync();
        if (user.Member is null)
        {
            user.Member = new MemberModel
            {
                PublicId = Guid.NewGuid(), Name = string.IsNullOrEmpty(user.DisplayName)
                    ? user.Email! : user.DisplayName, Email = user.Email!
            };
        }
        var loan = new LoanModel { Book = book, Member = user.Member, BorrowedAt = DateTime.UtcNow };
        context.Loans.Add(loan);
        await context.SaveChangesAsync();
        var response = new LoanResponse(loan.Id, book.PublicId, book.Title, loan.BorrowedAt);
        return CreatedAtAction(nameof(GetById), new { id = loan.Id }, response);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<LoanResponse>> GetById(int id)
    {
        LoanModel? loan = await context.Loans.Include(x => x.Book).SingleOrDefaultAsync(x => x.Id == id);
        if (loan is null) return NotFound();
        AppUser? user = await users.GetUserAsync(User);
        if (user is null) return Unauthorized();
        if (loan.MemberId != user.MemberId && !User.IsInRole("Librarian") && !User.IsInRole("Admin"))
        {
            return Forbid();
        }
        return Ok(new LoanResponse(loan.Id, loan.Book.PublicId, loan.Book.Title, loan.BorrowedAt));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        LoanModel? loan = await context.Loans.FindAsync(id);
        if (loan is null) return NotFound();
        AppUser? user = await users.GetUserAsync(User);
        if (user is null) return Unauthorized();
        if (loan.MemberId != user.MemberId && !User.IsInRole("Librarian") && !User.IsInRole("Admin"))
        {
            return Forbid();
        }
        context.Loans.Remove(loan);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
