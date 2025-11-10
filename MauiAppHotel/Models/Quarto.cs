namespace MauiAppHotel.Models
{
    public class Quarto
    {
        public string Descricao { get; set; } = string.Empty;

        // Valor da diária por adulto
        public decimal ValorDiariaAdulto { get; set; } = 250;

        // Valor da diária por criança
        public decimal ValorDiariaCrianca { get; set; } = 150;
    }
}
