using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SegurosApi.Models
{
        public class Vehiculo
        {
            public int Id { get; set; } 
            [Required]
            [MaxLength(10)]
            public string Placa { get; set; } = string.Empty;
            [Required]
            [MaxLength(100)]
            public string Marca { get; set; } = string.Empty;
            [Required]
            [MaxLength(50)]
            public string Modelo { get; set; } = string.Empty;
            [MaxLength(50)]
            public string? Color { get; set; }
            public int Anio { get; set; }
            [Column(TypeName = "decimal(18,2)")]
            public decimal ValorComercial { get; set; }
        }

}
