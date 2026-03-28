using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SegurosApi.Models
{
    public class Poliza
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string NumeroPoliza { get; set; } = string.Empty; // autogenerado
        public int ClienteId { get; set; }
        public int VehiculoId { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime FechaEmision { get; set; }
      
        [Column(TypeName = "datetime")]
        public DateTime FechaInicio { get; set; }

        [Column(TypeName = "datetime")]
        public DateTime FechaFin { get; set; } //vigencia anual de la póliza

        [Column(TypeName = "decimal(18,2)")]
        public decimal SumaAsegurada { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal PrimaTotal { get; set; }

        public Cliente? Cliente { get; set; }
        public Vehiculo? Vehiculo { get; set; }
        public List<PolizaCobertura> PolizaCoberturas { get; set; } = new();
    }
}
