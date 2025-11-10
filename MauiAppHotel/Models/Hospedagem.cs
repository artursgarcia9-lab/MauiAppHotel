using System;

namespace MauiAppHotel.Models
{
    public class Hospedagem
    {
        public Quarto QuartoSelecionado { get; set; }
        public int QntAdultos { get; set; }
        public int QntCriancas { get; set; }
        public DateTime DataCheckIn { get; set; }
        public DateTime DataCheckOut { get; set; }

        // Propriedade calculada: quantidade de noites
        public int Estadia => (DataCheckOut - DataCheckIn).Days;

        // Propriedade calculada: valor total
        public decimal ValorTotal =>
            (QuartoSelecionado.ValorDiariaAdulto * QntAdultos +
            QuartoSelecionado.ValorDiariaCrianca * QntCriancas
            ) * Estadia;

    }
}
