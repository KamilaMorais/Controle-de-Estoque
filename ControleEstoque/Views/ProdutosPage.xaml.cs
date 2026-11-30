namespace ControleEstoque.Views;

public partial class ProdutosPage : ContentPage
{
	public ProdutosPage()
	{
		InitializeComponent();

        ListaProdutos.ItemsSource = new List<Produto>
        {
            new Produto { Nome = "Farinha", Categoria = "Alimentos", Estoque = 5 },
            new Produto { Nome = "Açúcar", Categoria = "Alimentos", Estoque = 5 },
            new Produto { Nome = "Sabão", Categoria = "Limpeza", Estoque = 5 },
            new Produto { Nome = "Camiseta", Categoria = "Vestuário", Estoque = 5 }
        };
    }
}

public class Produto
{
    public string Nome { get; set; }
    public string Categoria { get; set; }
    public int Estoque { get; set; }
}
