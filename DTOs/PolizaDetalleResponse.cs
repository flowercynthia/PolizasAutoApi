namespace SegurosApi.DTOs
{
    public class PolizaDetalleResponse
    {
        public string NumeroPoliza { get; set; } = string.Empty;

        public string NombreCliente { get; set; } = string.Empty;

        public string Marca { get; set; }  = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Placa { get; set; } = string.Empty;
        public string? Color { get; set; }

        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        public decimal PrimaTotal { get; set; }

        public List<string> Coberturas { get; set; } = new();
    }
}
