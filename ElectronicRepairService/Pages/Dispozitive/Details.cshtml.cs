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
    public class DetailsModel : PageModel
    {
        private readonly ElectronicRepairService.Data.ApplicationDbContext _context;

        public DetailsModel(ElectronicRepairService.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public Dispozitiv Dispozitiv { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dispozitiv = await _context.Dispozitive.FirstOrDefaultAsync(m => m.DispozitivId == id);
            if (dispozitiv == null)
            {
                return NotFound();
            }
            else
            {
                Dispozitiv = dispozitiv;
            }
            return Page();
        }
    }
}
