namespace SegurosApi.DTOs
{
    public class EmitirPolizaRequest
    {
        public int ClienteId { get; set; }

        public VehiculoDto Vehiculo { get; set; }  = new VehiculoDto();

        public List<int> CoberturasIds { get; set; } = new();
    }
    public class VehiculoDto
    {
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
        public int Anio { get; set; }
        public decimal ValorComercial { get; set; }
    }
}
