using System.ComponentModel.DataAnnotations;

namespace ElectronicRepairService.Models
{
    public class ComandaReparatie
    {
        public int ComandaReparatieId { get; set; }

        [Required]
        public int DispozitivId { get; set; }
        public Dispozitiv? Dispozitiv { get; set; }

        [Display(Name = "Data creării")]
        public DateTime DataCrearii { get; set; } = DateTime.Now;

        [Required, StringLength(500)]
        [Display(Name = "Descriere problemă")]
        public string Problema { get; set; } = string.Empty;

        [Range(0, 100000)]
        [Display(Name = "Cost estimat (lei)")]
        public decimal CostEstimat { get; set; }

        [Range(0, 100000)]
        [Display(Name = "Avans plătit (lei)")]
        public decimal AvansPlatit { get; set; }

        [Required]
        [Display(Name = "Stare")]
        public int StareReparatieId { get; set; }
        public StareReparatie? StareReparatie { get; set; }

        [Display(Name = "Gata de ridicare la")]
        public DateTime? DataRidicare { get; set; }

        [StringLength(500)]
        [Display(Name = "Notă pentru client")]
        public string? NotaClient { get; set; }

        [StringLength(500)]
        [Display(Name = "Notă internă")]
        public string? NotaInterna { get; set; }

        // calcul automat
        [Display(Name = "Sumă rămasă (lei)")]
        public decimal SumaRamasa => Math.Max(CostEstimat - AvansPlatit, 0);
        public string? PozaBefore { get; set; }
        public string? PozaAfter { get; set; }

    }
}

