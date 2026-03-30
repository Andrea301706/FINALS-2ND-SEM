using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Library.Book.Infrastructure.Models;
using Library.Book.Infrastructure.Data;

namespace Library.Book.Pages.NewBook;

public class Index : PageModel
{
    private readonly SchoolDbContext _dbContext;

    public List<Infrastructure.Models.NewBooks> NewBooks { get; set; } = new List<Infrastructure.Models.NewBooks>();
    public string? Keyword { get; set; }
    public int? PageIndex { get; set; }
    public int? PageSize { get; set; }
    public int? TotalPages { get; set; }
    public int? TotalRecords { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; }

    public Index(SchoolDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task OnGet(
        int? pageIndex = 1,
        int? pageSize = 10,
        string? sortBy = "title",
        string? sortOrder = "asc",
        string? keyword = "")
    {
        keyword = keyword?.ToLower() ?? "";

        IQueryable<Infrastructure.Models.NewBooks> query = _dbContext.NewBooks;

        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(a =>
                a.ISBN.ToLower().Contains(keyword) ||
                a.Title.ToLower().Contains(keyword) ||
                a.Author.ToLower().Contains(keyword) ||
                a.Category.ToLower().Contains(keyword)||
                a.CopiesAvailable.ToString().Contains(keyword)

            );
        }

        sortBy = sortBy?.ToLower() ?? "title";
        sortOrder = sortOrder?.ToLower() ?? "asc";

        query = sortBy switch
        {
            "isbn" when sortOrder == "asc" => query.OrderBy(b => b.ISBN),
            "isbn" when sortOrder == "desc" => query.OrderByDescending(b => b.ISBN),
            "title" when sortOrder == "asc" => query.OrderBy(b => b.Title),
            "title" when sortOrder == "desc" => query.OrderByDescending(b => b.Title),
            "author" when sortOrder == "asc" => query.OrderBy(b => b.Author),
            "author" when sortOrder == "desc" => query.OrderByDescending(b => b.Author),
            "category" when sortOrder == "asc" => query.OrderBy(b => b.Category),
            "category" when sortOrder == "desc" => query.OrderByDescending(b => b.Category),
            "copiesavailable" when sortOrder == "asc" => query.OrderBy(b => b.CopiesAvailable),
            "copiesavailable" when sortOrder == "desc" => query.OrderByDescending(b => b.CopiesAvailable),
            _ => query.OrderBy(b => b.Title)
        };

        TotalRecords = await query.CountAsync();

        var skip = ((pageIndex ?? 1) - 1) * (pageSize ?? 10);
        var take = pageSize ?? 10;

        NewBooks = await query.Skip(skip).Take(take).ToListAsync();

        
        Keyword = keyword;
        PageIndex = pageIndex;
        PageSize = pageSize;
        TotalPages = (int)Math.Ceiling((double)TotalRecords.Value / take);
        SortBy = sortBy;
        SortOrder = sortOrder;
    }
}