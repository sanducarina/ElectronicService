using ElectronicRepairService.Data;
using ElectronicRepairService.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ElectronicRepairService.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<ComandaReparatie> LucrariFinalizate { get; set; } = new();

        public async Task OnGetAsync()
        {
            const int STATUS_PREDARE = 7;

            LucrariFinalizate = await _context.ComenziReparatie
                .Include(c => c.Dispozitiv)
                .Where(c => c.StareReparatieId == STATUS_PREDARE)
                .OrderByDescending(c => c.ComandaReparatieId)
                .Take(4)
                .ToListAsync();
        }
    }
}

