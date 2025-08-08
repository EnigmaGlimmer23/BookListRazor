using BookListRazor.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace BookListRazor.Controllers
{
    [Route("api/Author")]
    [ApiController]
    public class AuthorController : Controller
    {
        private readonly ApplicationDbContext _db;

        public AuthorController(ApplicationDbContext db)
        {
            _db = db;
        }
        [HttpGet]
        public async Task <IActionResult> GetAll()
        {
            return Json(new { data = await _db.Author.ToListAsync() });
        }

        [HttpDelete]

        public async Task<IActionResult> Delete(int id)
        {
            var AuthorFromDb = await _db.Author.FirstOrDefaultAsync(u => u.id == id);
            if (AuthorFromDb == null)
            {
                return Json(new { success = false, message = "Error while deleting" });

            }
            _db.Author.Remove(AuthorFromDb);
            await _db.SaveChangesAsync();
            return Json(new { success = true, message = "Deleted" });
        }
    }
}
