
namespace MauiAppTempoAgora.Models
{
    public class Tempo
    {
        public string? city { get; set; }
        public double? temp_max { get; set; }
        public string? description { get; set; }
        public double? speed { get; set; }
        public int? humidity { get; set; } // Adicione esta propriedade
        public string? sunrise { get; set; }
        public string? sunset { get; set; }
        public int? visibility { get; set; }
    }
}

