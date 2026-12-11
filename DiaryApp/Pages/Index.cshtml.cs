using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

using System.Dynamic;
using System.Security.Cryptography.X509Certificates;

namespace DiaryApp.Pages
{
    public class IndexModel : PageModel
    {

        private readonly DiaryDbContext _db;

        public IndexModel(DiaryDbContext db)
        {
            _db = db;
        }
        public List<DiaryEntry> Entries { get; set; } = new List<DiaryEntry>();
        public async Task OnGet()
        {
            Entries = await _db.Entries.OrderByDescending(e => e.Date).ToListAsync();
        }
        public class InputModel
        {
            public DateOnly Date { get; set; }
            public string Title { get; set; } = "";
            public string Content { get; set; } = "";
        }

        [BindProperty]
        public InputModel Input { get; set; } = new InputModel();
        public async Task<RedirectToPageResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var entry = new DiaryEntry
                {
                    Date = Input.Date,
                    Title = Input.Title,
                    Content = Input.Content,
                    UpdatedAt = DateTime.UtcNow
                };
                _db.Entries.Add(entry);
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }

     
    }
}
