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
    public class DeleteModel : PageModel
    {
        private readonly ElectronicRepairService.Data.ApplicationDbContext _context;

        public DeleteModel(ElectronicRepairService.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var comandareparatie = await _context.ComenziReparatie.FindAsync(id);
            if (comandareparatie != null)
            {
                ComandaReparatie = comandareparatie;
                _context.ComenziReparatie.Remove(ComandaReparatie);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
