using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ElectronicRepairService.Data;
using ElectronicRepairService.Models;

namespace ElectronicRepairService.Pages.ComenziReparatie
{
    public class EditModel : PageModel
    {
        private readonly ElectronicRepairService.Data.ApplicationDbContext _context;

        public EditModel(ElectronicRepairService.Data.ApplicationDbContext context)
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

            var comandareparatie =  await _context.ComenziReparatie.FirstOrDefaultAsync(m => m.ComandaReparatieId == id);
            if (comandareparatie == null)
            {
                return NotFound();
            }
            ComandaReparatie = comandareparatie;
           ViewData["DispozitivId"] = new SelectList(_context.Dispozitive, "DispozitivId", "Brand");
           ViewData["StareReparatieId"] = new SelectList(_context.StariReparatie, "StareReparatieId", "Denumire");
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(ComandaReparatie).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ComandaReparatieExists(ComandaReparatie.ComandaReparatieId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool ComandaReparatieExists(int id)
        {
            return _context.ComenziReparatie.Any(e => e.ComandaReparatieId == id);
        }
    }
}
