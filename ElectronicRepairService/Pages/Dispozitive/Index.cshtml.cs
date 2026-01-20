using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ElectronicRepairService.Data;
using ElectronicRepairService.Models;

namespace ElectronicRepairService.Pages.Dispozitive
{
    public class IndexModel : PageModel
    {
        private readonly ElectronicRepairService.Data.ApplicationDbContext _context;

        public IndexModel(ElectronicRepairService.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Dispozitiv> Dispozitiv { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Dispozitiv = await _context.Dispozitive
                .Include(d => d.Client).ToListAsync();
        }
    }
}
