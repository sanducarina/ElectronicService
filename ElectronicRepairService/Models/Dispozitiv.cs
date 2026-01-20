using System.ComponentModel.DataAnnotations;
using ElectronicRepairService.Enums;

namespace ElectronicRepairService.Models
{
    public class Dispozitiv
    {
        public int DispozitivId { get; set; }

        [Required]
        public int ClientId { get; set; }
        public Client? Client { get; set; }

        [Required]
        [Display(Name = "Tip dispozitiv")]
        public DeviceType TipDispozitiv { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Brand")]
        public string Brand { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [Display(Name = "Model")]
        public string Model { get; set; } = string.Empty;

        [StringLength(50)]
        [Display(Name = "Serie")]
        public string? Serie { get; set; }

        // relatie 1 -> N
        public ICollection<ComandaReparatie> ComenziReparatie { get; set; } = new List<ComandaReparatie>();
    }
}
