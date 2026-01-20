using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using ElectronicRepairService.Data;
using ElectronicRepairService.Models;

namespace ElectronicRepairService.Pages.ComenziReparatie
{
    public class CreateModel : PageModel
    {
        private readonly ElectronicRepairService.Data.ApplicationDbContext _context;

        public CreateModel(ElectronicRepairService.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["DispozitivId"] = new SelectList(_context.Dispozitive, "DispozitivId", "Brand");
        ViewData["StareReparatieId"] = new SelectList(_context.StariReparatie, "StareReparatieId", "Denumire");
            return Page();
        }

        [BindProperty]
        public ComandaReparatie ComandaReparatie { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.ComenziReparatie.Add(ComandaReparatie);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
