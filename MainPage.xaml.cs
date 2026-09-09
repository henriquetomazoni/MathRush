namespace MathRush;

public partial class MainPage : ContentPage
{
    private string _operacaoSelecionada = string.Empty;
    private readonly List<Button> _botoesOperacao;

    public MainPage()
    {
        InitializeComponent();
        _botoesOperacao = [BtnAdicao, BtnSubtracao, BtnMultiplicacao, BtnDivisao, BtnMisto];
    }

    private void Operacao_Clicked(object sender, EventArgs e)
    {
        if (sender is not Button botao || botao.CommandParameter is not string operacao)
            return;

        _operacaoSelecionada = operacao;

        foreach (var item in _botoesOperacao)
        {
            item.BackgroundColor = item == botao
                ? Color.FromArgb("#A3E635")
                : Color.FromArgb("#22D3EE");
            item.TextColor = Color.FromArgb("#082F49");
        }
    }

    private async void Iniciar_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_operacaoSelecionada))
        {
            await DisplayAlert("Operação", "Escolha uma operação antes de iniciar.", "OK");
            return;
        }

        var limite = RbFacil.IsChecked ? 10 : RbMedio.IsChecked ? 50 : 100;
        var nomeDificuldade = RbFacil.IsChecked ? "Fácil" : RbMedio.IsChecked ? "Médio" : "Difícil";

        await Navigation.PushAsync(new GamePage(_operacaoSelecionada, limite, nomeDificuldade));
    }
}
