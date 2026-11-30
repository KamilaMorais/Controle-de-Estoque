namespace ControleEstoque.Views;

public partial class MovimentacoesPage : ContentPage
{
	public MovimentacoesPage()
	{
		InitializeComponent();
	}
    private async void OnRegistrarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(ProdutoEntry.Text) || string.IsNullOrWhiteSpace(QuantidadeEntry.Text))
        {
            await DisplayAlert("Atenção", "Preencha o produto e a quantidade.", "OK");
            return;
        }

        await DisplayAlert("Sucesso", "Movimentação registrada!", "OK");

        // Limpa os campos após registrar
        ProdutoEntry.Text = string.Empty;
        QuantidadeEntry.Text = string.Empty;
    }
}