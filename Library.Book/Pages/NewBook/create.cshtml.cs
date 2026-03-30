using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Library.Book.Infrastructure.Data;
using Library.Book.Infrastructure.Models;

namespace Library.Book.Pages.NewBook
{
    public class Create : PageModel
    {
        private readonly SchoolDbContext _dbContext;

        // ✅ Bind all NewBooks fields
        [BindProperty]
        public string ISBN { get; set; } = "";

        [BindProperty]
        public string Title { get; set; } = "";

        [BindProperty]
        public string Author { get; set; } = "";

        [BindProperty]
        public string Category { get; set; } = "";

        [BindProperty]
        public int Copies { get; set; }

        public Create(SchoolDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public void OnPost()
        {

            var newBook = new Infrastructure.Models.NewBooks
            {
                ISBN = ISBN,
                Title = Title,
                Author = Author,
                Category = Category,
                CopiesAvailable = Copies
            };

            _dbContext.NewBooks.Add(newBook);
            _dbContext.SaveChanges();

             Response.Redirect("/books");
        }
    }
}
