using System.ComponentModel.DataAnnotations;

namespace SegurosApi.Models
{
    public class Cliente
    {
            public int Id { get; set; }
            [Required]
            [MaxLength(250)]
            public string Nombre { get; set; } = string.Empty;
            [Required]
            [MaxLength(20)]
            public string Identificacion { get; set; } = string.Empty;
            [MaxLength(250)]
            public string? Direccion { get; set; } = string.Empty;
            [MaxLength(20)]
            public string? Telefono { get; set; } = string.Empty;
            [MaxLength(20)]
            public string? Celular { get; set; } = string.Empty;
            [Required]
            [MaxLength(100)]
            [EmailAddress]
            public string Correo { get; set; } = string.Empty;

        public List<Poliza> Polizas { get; set; } = new();
    }
}
