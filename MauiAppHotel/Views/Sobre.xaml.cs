using Microsoft.Maui.Controls;

namespace MauiAppHotel.Views;

public partial class Sobre : ContentPage
{
    public Sobre()
    {
        InitializeComponent();
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        // Volta para a página anterior
        if (Navigation.NavigationStack.Count > 1)
        {
            await Navigation.PopAsync();
        }
        else
        {
            // Caso não haja página anterior, exibe alerta
            await DisplayAlertAsync("Aviso", "Não há página anterior para voltar.", "OK");
        }
    }
}
