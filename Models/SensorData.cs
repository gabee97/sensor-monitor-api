namespace SensorMonitorAPI.Models
{
    public class SensorData
    {
        public int Id { get; set; }
        public string? Tipo { get; set; }      // Ex: Temperatura, Umidade, Pressão
        public double Valor { get; set; }      // Ex: 28.5
        public DateTime DataHora { get; set; } // Ex: DateTime.Now
    }
}
