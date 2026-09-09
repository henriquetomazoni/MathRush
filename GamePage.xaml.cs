namespace MathRush;

public partial class GamePage : ContentPage
{
    private const int TotalQuestoes = 10;
    private const int TempoPorQuestao = 30;

    private readonly Random _random = new();
    private readonly string _modoEscolhido;
    private readonly int _limite;
    private readonly string _dificuldade;
    private readonly IDispatcherTimer _timer;

    private int _questaoAtual = 1;
    private int _pontuacao;
    private int _acertos;
    private int _erros;
    private int _sequencia;
    private int _melhorSequencia;
    private int _tempoRestante = TempoPorQuestao;
    private int _respostaCorreta;
    private bool _processando;

    public GamePage(string modoEscolhido, int limite, string dificuldade)
    {
        InitializeComponent();

        _modoEscolhido = modoEscolhido;
        _limite = limite;
        _dificuldade = dificuldade;

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += Timer_Tick;

        AtualizarCabecalho();
        GerarQuestao();
        ReiniciarTimer();
    }

    private void GerarQuestao()
    {
        var operacao = _modoEscolhido == "Misto" ? SortearOperacao() : _modoEscolhido;
        int a;
        int b;

        switch (operacao)
        {
            case "+":
                a = _random.Next(1, _limite + 1);
                b = _random.Next(1, _limite + 1);
                _respostaCorreta = a + b;
                break;

            case "-":
                a = _random.Next(1, _limite + 1);
                b = _random.Next(1, _limite + 1);
                if (b > a)
                    (a, b) = (b, a);
                _respostaCorreta = a - b;
                break;

            case "×":
                var limiteMultiplicacao = _limite == 100 ? 20 : _limite;
                a = _random.Next(1, limiteMultiplicacao + 1);
                b = _random.Next(1, limiteMultiplicacao + 1);
                _respostaCorreta = a * b;
                break;

            default:
                b = _random.Next(1, Math.Min(_limite, 20) + 1);
                _respostaCorreta = _random.Next(1, Math.Min(_limite, 20) + 1);
                a = b * _respostaCorreta;
                operacao = "÷";
                break;
        }

        LblPergunta.Text = $"{a} {operacao} {b} = ?";
    }

    private string SortearOperacao()
    {
        string[] operacoes = ["+", "-", "×", "÷"];
        return operacoes[_random.Next(operacoes.Length)];
    }

    private void ReiniciarTimer()
    {
        _tempoRestante = TempoPorQuestao;
        LblTempo.Text = $"{_tempoRestante}s";
        LblTempo.TextColor = Color.FromArgb("#F8FAFC");
        BarraTempo.Progress = 1;
        BarraTempo.ProgressColor = Color.FromArgb("#A3E635");
        _timer.Start();
    }

    private void Timer_Tick(object? sender, EventArgs e)
    {
        _tempoRestante--;
        LblTempo.Text = $"{_tempoRestante}s";
        BarraTempo.Progress = _tempoRestante / (double)TempoPorQuestao;

        if (_tempoRestante <= 10)
            BarraTempo.ProgressColor = Color.FromArgb("#FBBF24");

        if (_tempoRestante <= 5)
        {
            BarraTempo.ProgressColor = Color.FromArgb("#FB7185");
            LblTempo.TextColor = Color.FromArgb("#FB7185");
        }

        if (_tempoRestante <= 0)
        {
            _timer.Stop();
            _ = EncerrarQuestaoPorTempo();
        }
    }

    private async Task EncerrarQuestaoPorTempo()
    {
        if (_processando)
            return;

        _processando = true;
        _erros++;
        _sequencia = 0;
        LblFeedback.TextColor = Color.FromArgb("#FB7185");
        LblFeedback.Text = $"Tempo esgotado. Resposta correta: {_respostaCorreta}";
        AtualizarEstatisticas();
        BloquearResposta(true);

        await Task.Delay(900);
        AvancarQuestao();
    }

    private void Resposta_Completed(object sender, EventArgs e)
    {
        Responder_Clicked(sender, e);
    }

    private async void Responder_Clicked(object sender, EventArgs e)
    {
        if (_processando)
            return;

        if (!int.TryParse(TxtResposta.Text, out var resposta))
        {
            await DisplayAlert("Resposta inválida", "Digite um número inteiro para continuar.", "OK");
            return;
        }

        _processando = true;
        _timer.Stop();
        BloquearResposta(true);

        if (resposta == _respostaCorreta)
        {
            _acertos++;
            _sequencia++;
            _melhorSequencia = Math.Max(_melhorSequencia, _sequencia);

            var basePontos = _limite <= 10 ? 10 : _limite <= 50 ? 20 : 30;
            var bonusSequencia = Math.Min(_sequencia * 2, 10);
            var pontosGanhos = basePontos + _tempoRestante + bonusSequencia;
            _pontuacao += pontosGanhos;

            LblFeedback.TextColor = Color.FromArgb("#A3E635");
            LblFeedback.Text = $"Correto! +{pontosGanhos} pontos";
        }
        else
        {
            _erros++;
            _sequencia = 0;
            LblFeedback.TextColor = Color.FromArgb("#FB7185");
            LblFeedback.Text = $"Incorreto. Resposta correta: {_respostaCorreta}";
        }

        AtualizarEstatisticas();
        await Task.Delay(850);
        AvancarQuestao();
    }

    private void AvancarQuestao()
    {
        _questaoAtual++;

        if (_questaoAtual > TotalQuestoes)
        {
            FinalizarPartida();
            return;
        }

        TxtResposta.Text = string.Empty;
        LblFeedback.Text = string.Empty;
        _processando = false;
        BloquearResposta(false);
        AtualizarCabecalho();
        GerarQuestao();
        ReiniciarTimer();
        TxtResposta.Focus();
    }

    private async void FinalizarPartida()
    {
        _timer.Stop();
        await Navigation.PushAsync(new ResultPage(_pontuacao, _acertos, _erros, _melhorSequencia, _modoEscolhido, _dificuldade));
    }

    private void AtualizarCabecalho()
    {
        LblQuestao.Text = $"Questão {_questaoAtual} de {TotalQuestoes}";
        LblModo.Text = $"{NomeModo(_modoEscolhido)} · {_dificuldade}";
        BarraQuestoes.Progress = _questaoAtual / (double)TotalQuestoes;
    }

    private void AtualizarEstatisticas()
    {
        LblPontuacao.Text = $"{_pontuacao} pts";
        LblAcertos.Text = _acertos.ToString();
        LblSequencia.Text = _sequencia.ToString();
    }

    private static string NomeModo(string modo) => modo switch
    {
        "+" => "Adição",
        "-" => "Subtração",
        "×" => "Multiplicação",
        "÷" => "Divisão",
        _ => "Modo misto"
    };

    private void BloquearResposta(bool bloquear)
    {
        TxtResposta.IsEnabled = !bloquear;
        BtnResponder.IsEnabled = !bloquear;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _timer.Stop();
    }
}
