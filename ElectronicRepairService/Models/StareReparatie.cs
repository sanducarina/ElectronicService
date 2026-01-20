using System.ComponentModel.DataAnnotations;

namespace ElectronicRepairService.Models
{
    public class StareReparatie
    {
        public int StareReparatieId { get; set; }

        [Required, StringLength(50)]
        [Display(Name = "Stare reparație")]
        public string Denumire { get; set; } = string.Empty;

        public ICollection<ComandaReparatie> ComenziReparatie { get; set; } = new List<ComandaReparatie>();
    }
}

