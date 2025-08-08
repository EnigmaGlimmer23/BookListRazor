using BookListRazor.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookListRazor.Pages.AuthorList
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public IndexModel(ApplicationDbContext db)
        {
            _db = db;
        }
        public IEnumerable<Author> Authors { get; set; }
        public async Task OnGet()
        {
            Authors = await _db.Author.ToListAsync();
        }
        public async Task <IActionResult> OnPostDelete(int id)
        {
            var Author = await _db.Author.FindAsync(id);
            if (Author == null)
            {
                return NotFound();
            }
            _db.Author.Remove(Author);  
            await _db.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
