public class Atividade
{
    private static readonly Dictionary<string, int> _contagemAtividades = new Dictionary<string, int>();
    private string _nome;
    private string _descricao;
    private int _duracao;

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    public void ExibirMensagemInicial()
    {
        Console.WriteLine($"\n--- {_nome} ---\n");
        Console.WriteLine(_descricao);
        Console.Write("\nPor quantos segundos você gostaria de realizar esta atividade? ");

        while (!int.TryParse(Console.ReadLine(), out _duracao) || _duracao <= 0)
        {
            Console.Write("Digite um número inteiro maior que zero: ");
        }
    }

    public void ExibirPreparacao()
    {
        Console.WriteLine("\nPrepare-se...");
        ExibirAnimacao(3);
    }

    public void ExibirContagem(int segundos)
    {
        for (int segundo = segundos; segundo > 0; segundo--)
        {
            Console.Write($"{segundo} ");
            Thread.Sleep(1000);
        }

        Console.WriteLine();
    }

    public void ExibirAnimacao(int segundos)
    {
        char[] caracteres = { '|', '/', '-', '\\' };
        int passos = segundos * 4;

        for (int passo = 0; passo < passos; passo++)
        {
            Console.Write(caracteres[passo % caracteres.Length]);
            Thread.Sleep(250);
            Console.Write("\b \b");
        }

        Console.WriteLine();
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine("\nBom trabalho!");
        ExibirAnimacao(3);
        Console.WriteLine($"Você completou {_nome} por {_duracao} segundos.");
        ExibirAnimacao(3);

        if (!_contagemAtividades.ContainsKey(_nome))
        {
            _contagemAtividades[_nome] = 0;
        }

        _contagemAtividades[_nome]++;
    }

    public static void ExibirResumoAtividades()
    {
        Console.WriteLine("\nResumo das atividades realizadas:");
        foreach (KeyValuePair<string, int> atividade in _contagemAtividades)
        {
            Console.WriteLine($"{atividade.Key}: {atividade.Value}");
        }
    }

    protected static string ObterItemAleatorioSemRepeticao(
        List<string> itens,
        List<string> itensDisponiveis,
        Random gerador)
    {
        if (itensDisponiveis.Count == 0)
        {
            itensDisponiveis.AddRange(itens);
        }

        int indice = gerador.Next(itensDisponiveis.Count);
        string itemEscolhido = itensDisponiveis[indice];
        itensDisponiveis.RemoveAt(indice);
        return itemEscolhido;
    }

    public int ObterDuracao()
    {
        return _duracao;
    }
}
