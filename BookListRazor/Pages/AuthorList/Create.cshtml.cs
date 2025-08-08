using BookListRazor.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BookListRazor.Pages.AuthorList
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _db;
        public CreateModel(ApplicationDbContext db)
        {
            _db = db;
        }
        [BindProperty]
        public  Author Author { get; set; }

        public void OnGet() 
        {

        }
        public async Task<IActionResult> OnPost() 
        {
            if (ModelState.IsValid)
            {
               await _db.Author.AddAsync(Author);
               await _db.SaveChangesAsync();
               return RedirectToPage("Index");

            }

            else
            {
                return Page();  
            }
            
        }
         
    }
}
