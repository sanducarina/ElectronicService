using ElectronicRepairService.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace ElectronicRepairService.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clienti { get; set; } = default!;
        public DbSet<Dispozitiv> Dispozitive { get; set; } = default!;
        public DbSet<ComandaReparatie> ComenziReparatie { get; set; } = default!;
        public DbSet<StareReparatie> StariReparatie { get; set; } = default!;
    }
}
