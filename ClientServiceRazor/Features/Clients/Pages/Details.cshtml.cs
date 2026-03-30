using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClientServiceRazor.Features.Data;
using ClientServiceRazor.Features.Clients.ViewModels;
using ClientServiceRazor.Features.Clients.Models;

namespace ClientServiceRazor.Features.Clients.Pages
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public DetailsModel(ApplicationDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public ClientViewModel NewClient { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public System.Guid Id { get; set; }

        public async Task<IActionResult> OnGetAsync(System.Guid id)
        {
            var client = await _db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
            if (client == null) return NotFound();

            Id = client.Id;
            NewClient.Surname = client.Surname;
            NewClient.FirstName = client.FirstName;
            NewClient.Patronymic = client.Patronymic;
            NewClient.Email = client.Email;
            NewClient.BirthDate = client.BirthDate;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var client = await _db.Clients.FirstOrDefaultAsync(c => c.Id == Id);
            if (client == null) return NotFound();

            client.Surname = NewClient.Surname;
            client.FirstName = NewClient.FirstName;
            client.Patronymic = NewClient.Patronymic;
            client.Email = NewClient.Email;
            client.BirthDate = NewClient.BirthDate;

            await _db.SaveChangesAsync();

            return RedirectToPage("/Features/Clients/Pages/Index");
        }
    }
}
