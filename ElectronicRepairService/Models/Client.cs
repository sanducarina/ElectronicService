using System.ComponentModel.DataAnnotations;

namespace ElectronicRepairService.Models
{
    public class Client
    {
        public int ClientId { get; set; }

        [Required, StringLength(100)]
        [Display(Name = "Nume complet")]
        public string NumeComplet { get; set; } = string.Empty;

        [Required, StringLength(20)]
        [Display(Name = "Telefon")]
        public string Telefon { get; set; } = string.Empty;

        [Required, EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        // relatie 1 -> N
        public ICollection<Dispozitiv> Dispozitive { get; set; } = new List<Dispozitiv>();
    }
}

