namespace backendcriptos.Models
{
    public class transacciones
    {
        public int Id { get; set; }
        public string Cripto { get; set; }
        public string Exchange { get; set; }
        public string? Accion { get; set; }
        public DateTime? Fecha { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Costo { get; set; }
    }
}
