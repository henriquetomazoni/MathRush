namespace MathRush;

public partial class ResultPage : ContentPage
{
    public ResultPage(int pontuacao, int acertos, int erros, int melhorSequencia, string modo, string dificuldade)
    {
        InitializeComponent();

        LblPontuacao.Text = pontuacao.ToString();
        LblAcertos.Text = acertos.ToString();
        LblErros.Text = erros.ToString();
        LblSequencia.Text = melhorSequencia.ToString();
        LblResumoModo.Text = $"{NomeModo(modo)} · {dificuldade}";

        (LblIcone.Text, LblClassificacao.Text) = acertos switch
        {
            >= 9 => ("🏆", "Excelente desempenho!"),
            >= 7 => ("⭐", "Muito bom! Continue assim."),
            >= 5 => ("👍", "Bom resultado. Você está evoluindo."),
            _ => ("🚀", "Continue praticando e tente novamente.")
        };
    }

    private async void JogarNovamente_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }

    private static string NomeModo(string modo) => modo switch
    {
        "+" => "Adição",
        "-" => "Subtração",
        "×" => "Multiplicação",
        "÷" => "Divisão",
        _ => "Modo misto"
    };
}
