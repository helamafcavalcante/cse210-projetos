public class AtividadeReflexao : Atividade
{
    private static readonly List<string> _prompts = new List<string>
    {
        "Pense em uma ocasião em que você defendeu outra pessoa.",
        "Pense em uma ocasião em que você fez algo realmente difícil.",
        "Pense em uma ocasião em que você ajudou alguém necessitado.",
        "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
    };

    private static readonly List<string> _promptsDisponiveis = new List<string>();
    private static readonly List<string> _perguntas = new List<string>
    {
        "Por que essa experiência foi significativa para você?",
        "Você já fez algo assim antes?",
        "Como você começou?",
        "Como você se sentiu quando terminou?",
        "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
        "Qual é a sua coisa favorita sobre essa experiência?",
        "O que você pode aprender com essa experiência que se aplica a outras situações?",
        "O que você aprendeu sobre si mesmo por meio dessa experiência?",
        "Como você pode manter essa experiência em mente no futuro?"
    };

    private static readonly List<string> _perguntasDisponiveis = new List<string>();
    private static readonly Random _gerador = new Random();

    public AtividadeReflexao()
        : base(
            "Atividade de reflexão",
            "Esta atividade ajudará você a refletir sobre momentos da sua vida em que demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que tem e como pode usá-lo em outros aspectos da sua vida.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();
        ExibirPreparacao();
        Console.WriteLine($"\n{ObterPromptAleatorio()}");
        Console.WriteLine("Quando estiver pronto, considere as seguintes perguntas:");
        ExibirAnimacao(5);

        DateTime horaFinal = DateTime.Now.AddSeconds(ObterDuracao());
        while (DateTime.Now < horaFinal)
        {
            Console.WriteLine($"\n> {ObterPerguntaAleatoria()}");
            int segundosRestantes = (int)(horaFinal - DateTime.Now).TotalSeconds;
            int segundosDePausa = Math.Min(5, segundosRestantes);
            if (segundosDePausa < 1)
            {
                segundosDePausa = 1;
            }

            ExibirAnimacao(segundosDePausa);
        }

        ExibirMensagemFinal();
    }

    public string ObterPromptAleatorio()
    {
        return ObterItemAleatorioSemRepeticao(_prompts, _promptsDisponiveis, _gerador);
    }

    public string ObterPerguntaAleatoria()
    {
        return ObterItemAleatorioSemRepeticao(_perguntas, _perguntasDisponiveis, _gerador);
    }
}
