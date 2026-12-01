using System.Diagnostics;
using Microsoft.Maui.Dispatching;

namespace DesafioMatematico;

public partial class MainPage : ContentPage
{
    private const int TotalQuestoes = 10;
    private const int Segundos = 30;
    private readonly List<string> operacoes = new();
    private readonly Stopwatch relogio = new();
    private readonly IDispatcherTimer timer;
    private int questao, correta, pontos, acertos, expiradas;
    private int limite, dificuldade;
    private bool aguardando;

    public MainPage()
    {
        InitializeComponent();
        nivel.SelectedIndex = 0;
        timer = Dispatcher.CreateTimer();
        timer.Interval = TimeSpan.FromMilliseconds(200);
        timer.Tick += (_, _) => AtualizarTempo();
    }

    private void Iniciar(object sender, EventArgs e)
    {
        operacoes.Clear();
        if (adicao.IsChecked) operacoes.Add("+");
        if (subtracao.IsChecked) operacoes.Add("−");
        if (multiplicacao.IsChecked) operacoes.Add("×");
        if (divisao.IsChecked) operacoes.Add("÷");
        if (operacoes.Count == 0)
        {
            aviso.Text = "Selecione ao menos uma operação.";
            return;
        }

        dificuldade = nivel.SelectedIndex + 1;
        limite = dificuldade switch { 1 => 10, 2 => 50, _ => 100 };
        questao = pontos = acertos = expiradas = 0;
        aviso.Text = "";
        configuracao.IsVisible = false;
        partida.IsVisible = true;
        NovaQuestao();
    }

    private void NovaQuestao()
    {
        questao++;
        string operador = operacoes[Random.Shared.Next(operacoes.Count)];
        int a = Random.Shared.Next(1, limite + 1);
        int b = Random.Shared.Next(1, limite + 1);
        switch (operador)
        {
            case "+":
                correta = a + b;
                break;
            case "−":
                if (a < b) (a, b) = (b, a);
                correta = a - b;
                break;
            case "×":
                correta = a * b;
                break;
            default:
                correta = Random.Shared.Next(1, limite / b + 1);
                a = b * correta;
                break;
        }

        andamento.Text = $"Questão {questao} de {TotalQuestoes} · {pontos} pontos";
        progresso.Progress = (double)questao / TotalQuestoes;
        pergunta.Text = $"{a} {operador} {b} = ?";
        entrada.Text = "";
        entrada.IsEnabled = confirmar.IsEnabled = true;
        feedback.Text = "";
        proxima.IsVisible = false;
        aguardando = true;
        relogio.Restart();
        AtualizarTempo();
        timer.Start();
    }

    private void AtualizarTempo()
    {
        if (!aguardando) return;
        double restante = Math.Max(0, Segundos - relogio.Elapsed.TotalSeconds);
        tempo.Text = $"Tempo: {Math.Ceiling(restante)} s";
        barraTempo.Progress = restante / Segundos;
        barraTempo.ProgressColor = restante <= 5 ? Colors.Red : Colors.SeaGreen;
        if (restante == 0)
        {
            expiradas++;
            EncerrarQuestao($"Tempo esgotado. Resposta: {correta}.");
        }
    }

    private void Responder(object sender, EventArgs e)
    {
        AtualizarTempo();
        if (!aguardando) return;
        if (!int.TryParse(entrada.Text, out int resposta))
        {
            feedback.Text = "Digite um número inteiro.";
            return;
        }

        if (resposta == correta)
        {
            acertos++;
            int bonus = (int)Math.Max(0, Segundos - relogio.Elapsed.TotalSeconds);
            int ganho = dificuldade * 10 + bonus;
            pontos += ganho;
            EncerrarQuestao($"Correto! +{ganho} pontos ({bonus} de bônus).");
        }
        else
            EncerrarQuestao($"Incorreto. Resposta: {correta}.");
    }

    private void EncerrarQuestao(string mensagem)
    {
        aguardando = false;
        timer.Stop();
        relogio.Stop();
        entrada.IsEnabled = confirmar.IsEnabled = false;
        feedback.Text = mensagem;
        andamento.Text = $"Questão {questao} de {TotalQuestoes} · {pontos} pontos";
        proxima.Text = questao == TotalQuestoes ? "Ver resultado" : "Próxima questão";
        proxima.IsVisible = true;
    }

    private void Avancar(object sender, EventArgs e)
    {
        if (aguardando) return;
        if (questao < TotalQuestoes)
        {
            NovaQuestao();
            return;
        }

        string desempenho = acertos >= 8 ? "Excelente" : acertos >= 5 ? "Bom" : "Continue praticando";
        estatisticas.Text = $"Pontuação: {pontos}\nAcertos: {acertos}/{TotalQuestoes}\n" +
            $"Respostas incorretas: {TotalQuestoes - acertos - expiradas}\n" +
            $"Tempo esgotado: {expiradas}\nDesempenho: {desempenho}";
        partida.IsVisible = false;
        fim.IsVisible = true;
    }

    private void Reiniciar(object sender, EventArgs e)
    {
        fim.IsVisible = false;
        configuracao.IsVisible = true;
    }
}
