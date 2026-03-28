namespace SegurosApi.Models
{
    public class PolizaCobertura
    {
        public int Id { get; set; }
        public int PolizaId { get; set; }
        public int CoberturaId { get; set; }

        public Poliza? Poliza { get; set; }
        public Cobertura? Cobertura { get; set; }
    }
}
