using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SegurosApi.Models
{
    public class Cobertura
    {
        
        public int Id { get; set; }
        [Required]
        [MaxLength(250)]
        public string Nombre { get; set; } = string.Empty;
        [Column(TypeName = "decimal(18,2)")]
        public decimal MontoCobertura { get; set; }
    }
}
