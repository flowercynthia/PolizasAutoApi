namespace SegurosApi.DTOs
{
    public class PolizaResumenResponse
    {
        public int Id { get; set; }
        public string NumeroPoliza { get; set; } = string.Empty;
        public string NombreCliente { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public DateTime FechaEmision { get; set; }
        public decimal PrimaTotal { get; set; }
    }
}
