using MauiAppHotel.Models;
using Microsoft.Extensions.DependencyInjection;

namespace MauiAppHotel
{
    public partial class App : Application
    {

        // Torna a lista acessível de qualquer página (sem precisar instanciar App)
        public static List<Quarto> lista_quartos { get; private set; } = new();

        public App()
        
        {
            InitializeComponent();

            // Inicializa a lista de quartos
            lista_quartos = new List<Quarto>
            {
                new Quarto { Descricao = "Suíte Simples", ValorDiariaAdulto = 120, ValorDiariaCrianca = 60 },
                new Quarto { Descricao = "Suíte Casal", ValorDiariaAdulto = 180, ValorDiariaCrianca = 90 },
                new Quarto { Descricao = "Suíte Luxo", ValorDiariaAdulto = 250, ValorDiariaCrianca = 125 }
            };
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}