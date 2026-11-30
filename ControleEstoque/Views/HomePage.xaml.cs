namespace ControleEstoque.Views;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

    private async void OnProdutosCardTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//ProdutosPage");
    }

    private async void OnAlertasCardTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//AlertasPage");
    }

    private async void OnMovimentacoesCardTapped(object sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("//MovimentacoesPage");
    }
}