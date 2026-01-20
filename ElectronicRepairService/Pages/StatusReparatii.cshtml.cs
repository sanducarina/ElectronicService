using ElectronicRepairService.Data;
using ElectronicRepairService.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ElectronicRepairService.Pages
{
    [Authorize] // trebuie sa fie logat (client sau angajat)
    public class StatusReparatiiModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public StatusReparatiiModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public string? Email { get; set; }

        public List<ComandaReparatie> Comenzi { get; set; } = new();

        public async Task OnGetAsync(string? email)
        {
            Email = email;

            var query = _context.ComenziReparatie
                .Include(c => c.StareReparatie)
                .Include(c => c.Dispozitiv)
                    .ThenInclude(d => d.Client)
                .AsQueryable();

            if (User.IsInRole("Angajat"))
            {
                Comenzi = await query
                    .OrderByDescending(c => c.DataCrearii)
                    .ToListAsync();
                return;
            }

            if (!string.IsNullOrWhiteSpace(email))
            {
                Comenzi = await query
                    .Where(c => c.Dispozitiv.Client.Email == email)
                    .OrderByDescending(c => c.DataCrearii)
                    .ToListAsync();
            }
        }
    }
}

