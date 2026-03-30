using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Library.Book.Infrastructure.Models;
using Library.Book.Infrastructure.Data;

namespace Library.Book.Pages.NewBook
{
    public class Delete : PageModel
    {
        private readonly SchoolDbContext _dbContext;

        [BindProperty] public int Id { get; set; }
        [BindProperty] public string ISBN { get; set; } = "";
        [BindProperty] public string Title { get; set; } = "";
        [BindProperty] public string Author { get; set; } = "";
        [BindProperty] public string Category { get; set; } = "";
        [BindProperty] public int Copies { get; set; }

        public Delete(SchoolDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task OnGet(int? id = null)
    {
        if (id.HasValue)
        {
            var book = await _dbContext.NewBooks.FindAsync(id.Value);
            if (book != null)
            {
                 Id = book.Id;
                    ISBN = book.ISBN;
                    Title = book.Title;
                    Author = book.Author;
                    Category = book.Category;
                    Copies = book.CopiesAvailable;
            }
        }
    }

       public async Task OnPost()
    {
        if (Id > 0)
        {
            var book = await _dbContext.NewBooks.FindAsync(Id);
            if (book != null)
            {
                    Id = book.Id;
                    ISBN = book.ISBN;
                    Title = book.Title;
                    Author = book.Author;
                    Category = book.Category;
                    Copies = book.CopiesAvailable;
            }
     

            _dbContext.NewBooks.Remove(book);
            _dbContext.SaveChanges();
        }
        Response.Redirect("/books");

}
    }
}