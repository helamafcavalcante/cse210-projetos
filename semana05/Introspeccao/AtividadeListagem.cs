public class AtividadeListagem : Atividade
{
    private static readonly List<string> _prompts = new List<string>
    {
        "Quem são as pessoas que você aprecia?",
        "Quais são seus pontos fortes pessoais?",
        "Quem são as pessoas que você ajudou esta semana?",
        "Quando você sentiu o Espírito Santo neste mês?",
        "Quem são alguns dos seus heróis pessoais?"
    };

    private static readonly List<string> _promptsDisponiveis = new List<string>();
    private List<string> _itens = new List<string>();
    private static readonly Random _gerador = new Random();

    public AtividadeListagem()
        : base(
            "Atividade de listagem",
            "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que liste o máximo de coisas que puder em uma determinada área.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();
        ExibirPreparacao();
        Console.WriteLine($"\n{ObterPromptAleatorio()}");
        Console.WriteLine("Prepare-se para começar a listar:");
        ExibirContagem(Math.Min(5, ObterDuracao()));
        Console.WriteLine("Digite um item por linha e pressione Enter:");

        ObterQuantidadeItens();

        Console.WriteLine($"\nVocê listou {_itens.Count} itens.");
        ExibirMensagemFinal();
    }

    public string ObterPromptAleatorio()
    {
        return ObterItemAleatorioSemRepeticao(_prompts, _promptsDisponiveis, _gerador);
    }

    public int ObterQuantidadeItens()
    {
        _itens.Clear();
        DateTime horaFinal = DateTime.Now.AddSeconds(ObterDuracao());
        Console.Write("> ");

        while (DateTime.Now < horaFinal)
        {
            string item = Console.ReadLine();
            if (item == null)
            {
                break;
            }

            if (DateTime.Now <= horaFinal && item.Trim() != "")
            {
                _itens.Add(item);
            }

            if (DateTime.Now < horaFinal)
            {
                Console.Write("> ");
            }
        }

        return _itens.Count;
    }
}
