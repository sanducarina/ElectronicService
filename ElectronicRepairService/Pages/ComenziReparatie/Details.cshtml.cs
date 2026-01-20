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
    public class DetailsModel : PageModel
    {
        private readonly ElectronicRepairService.Data.ApplicationDbContext _context;

        public DetailsModel(ElectronicRepairService.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public ComandaReparatie ComandaReparatie { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comandareparatie = await _context.ComenziReparatie.FirstOrDefaultAsync(m => m.ComandaReparatieId == id);
            if (comandareparatie == null)
            {
                return NotFound();
            }
            else
            {
                ComandaReparatie = comandareparatie;
            }
            return Page();
        }
    }
}
