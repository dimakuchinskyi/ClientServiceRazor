using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClientServiceRazor.Features.Data;
using ClientServiceRazor.Features.Clients.ViewModels;
using ClientServiceRazor.Features.Clients.Models;

namespace ClientServiceRazor.Features.Clients.Pages
{
    public class AddressModel : PageModel
    {
        private readonly ApplicationDbContext _db;

        public AddressModel(ApplicationDbContext db)
        {
            _db = db;
        }

        [BindProperty]
        public AddressViewModel Address { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(System.Guid clientId)
        {
            var client = await _db.Clients.AsNoTracking().FirstOrDefaultAsync(c => c.Id == clientId);
            if (client == null) return NotFound();

            Address.ClientId = clientId;

            var address = await _db.Addresses.AsNoTracking().FirstOrDefaultAsync(a => a.ClientId == clientId);
            if (address != null)
            {
                Address.Country = address.Country;
                Address.Region = address.Region;
                Address.Area = address.Area;
                Address.City = address.City;
                Address.Street = address.Street;
                Address.Building = address.Building;
                Address.Apartment = address.Apartment;
                Address.Entrance = address.Entrance;
                Address.Room = address.Room;
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var client = await _db.Clients.FirstOrDefaultAsync(c => c.Id == Address.ClientId);
            if (client == null) return NotFound();

            var existing = await _db.Addresses.FirstOrDefaultAsync(a => a.ClientId == Address.ClientId);
            if (existing == null)
            {
                var addr = new Address
                {
                    Id = System.Guid.NewGuid(),
                    ClientId = Address.ClientId,
                    Country = Address.Country,
                    Region = Address.Region,
                    Area = Address.Area,
                    City = Address.City,
                    Street = Address.Street,
                    Building = Address.Building,
                    Apartment = Address.Apartment,
                    Entrance = Address.Entrance,
                    Room = Address.Room,
                    CreatedAt = System.DateTimeOffset.UtcNow
                };
                _db.Addresses.Add(addr);
            }
            else
            {
                existing.Country = Address.Country;
                existing.Region = Address.Region;
                existing.Area = Address.Area;
                existing.City = Address.City;
                existing.Street = Address.Street;
                existing.Building = Address.Building;
                existing.Apartment = Address.Apartment;
                existing.Entrance = Address.Entrance;
                existing.Room = Address.Room;
            }

            await _db.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(System.Guid clientId)
        {
            var existing = await _db.Addresses.FirstOrDefaultAsync(a => a.ClientId == clientId);
            if (existing != null)
            {
                _db.Addresses.Remove(existing);
                await _db.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
