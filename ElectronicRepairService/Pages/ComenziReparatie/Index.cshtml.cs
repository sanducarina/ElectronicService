using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ElectronicRepairService.Data;
using ElectronicRepairService.Models;

namespace ElectronicRepairService.Pages.ComenziReparatie
{
    public class IndexModel : PageModel
    {
        private readonly ElectronicRepairService.Data.ApplicationDbContext _context;

        public IndexModel(ElectronicRepairService.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<ComandaReparatie> ComandaReparatie { get;set; } = default!;

        public async Task OnGetAsync()
        {
            ComandaReparatie = await _context.ComenziReparatie
                .Include(c => c.Dispozitiv)
                .Include(c => c.StareReparatie)
                .ToListAsync();
        }
    }
}
