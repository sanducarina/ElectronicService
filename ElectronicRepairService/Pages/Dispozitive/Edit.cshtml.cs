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

namespace ElectronicRepairService.Pages.Dispozitive
{
    public class EditModel : PageModel
    {
        private readonly ElectronicRepairService.Data.ApplicationDbContext _context;

        public EditModel(ElectronicRepairService.Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Dispozitiv Dispozitiv { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var dispozitiv =  await _context.Dispozitive.FirstOrDefaultAsync(m => m.DispozitivId == id);
            if (dispozitiv == null)
            {
                return NotFound();
            }
            Dispozitiv = dispozitiv;
           ViewData["ClientId"] = new SelectList(_context.Clienti, "ClientId", "Email");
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

            _context.Attach(Dispozitiv).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DispozitivExists(Dispozitiv.DispozitivId))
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

        private bool DispozitivExists(int id)
        {
            return _context.Dispozitive.Any(e => e.DispozitivId == id);
        }
    }
}
