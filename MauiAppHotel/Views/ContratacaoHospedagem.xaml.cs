using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    public ContratacaoHospedagem()
    {
        InitializeComponent();

        // Lista de quartos
        pck_quarto.ItemsSource = App.lista_quartos; // Acesso estático

        // Datas do DatePicker
        DateTime hoje = DateTime.Now;
        dtpck_checkin.MinimumDate = hoje;
        dtpck_checkin.MaximumDate = hoje.AddMonths(1);

        DateTime checkin = dtpck_checkin.Date ?? hoje;
        dtpck_checkout.MinimumDate = checkin.AddDays(1);
        dtpck_checkout.MaximumDate = checkin.AddMonths(6);
    }

    private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
    {
        DateTime dataCheckIn = dtpck_checkin.Date ?? DateTime.Now;
        dtpck_checkout.MinimumDate = dataCheckIn.AddDays(1);
        dtpck_checkout.MaximumDate = dataCheckIn.AddMonths(6);
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (pck_quarto.SelectedItem == null)
            {
                await DisplayAlert("Ops", "Selecione uma suíte antes de avançar.", "OK");
                return;
            }

            Hospedagem hospedagem = new Hospedagem
            {
                QuartoSelecionado = (Quarto)pck_quarto.SelectedItem,
                QntAdultos = (int)stp_adultos.Value,
                QntCriancas = (int)stp_criancas.Value,
                DataCheckIn = dtpck_checkin.Date ?? DateTime.Now,
                DataCheckOut = dtpck_checkout.Date ?? DateTime.Now.AddDays(1)
            };

            await Navigation.PushAsync(new HospedagemContratada
            {
                BindingContext = hospedagem
            });
        }
        catch (Exception ex)
        {
            await DisplayAlert("Ops", ex.Message, "OK");
        }
    }

    private async void OnSobreClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Sobre());
    }
}
