using BookListRazor.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace BookListRazor.Pages.AuthorList
{
    public class EditModel : PageModel
    {
       private ApplicationDbContext _db;

        public EditModel(ApplicationDbContext db)
        {
            _db = db;
        }
        [BindProperty]
        public Author Author { get; set; }
        public async Task OnGet(int id)
        {
            Author = await _db.Author.FindAsync(id);
        }

        public async Task<IActionResult> OnPost()
        {
            if (ModelState.IsValid)
            {
                var AuthorFromDb = await _db.Author.FindAsync(Author.id);
                AuthorFromDb.Name = Author.Name;
                AuthorFromDb.DOB = Author.DOB;
                AuthorFromDb.Country = Author.Country;

                await _db.SaveChangesAsync();
                return RedirectToPage("Index");
            }
            return RedirectToPage();
        }
    }
}
