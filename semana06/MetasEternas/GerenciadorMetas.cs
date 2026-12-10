using System;
using System.Collections.Generic;
using System.IO;

public class GerenciadorMetas
{
    private List<Meta> _metas = new List<Meta>();
    private int _pontuacao;

    public GerenciadorMetas()
    {
        _metas.Add(new MetaEterna(
            "Ir para a academia",
            "Treinar na academia",
            200));

        _metas.Add(new MetaEterna(
            "Ler as escrituras",
            "Dedicar tempo para ler as escrituras",
            200));

        _metas.Add(new MetaEterna(
            "Estudar",
            "Dedicar tempo aos estudos",
            200));

        _metas.Add(new MetaSimples(
            "Participar de uma maratona",
            "Participar de uma maratona completa",
            500));

        _metas.Add(new MetaSimples(
            "Viajar internacionalmente",
            "Realizar uma viagem internacional",
            500));

        _metas.Add(new MetaSimples(
            "Se formar na faculdade",
            "Concluir o curso e receber o diploma",
            500));
    }

    public void Iniciar()
    {
        bool executando = true;

        while (executando)
        {
            Console.WriteLine();
            Console.WriteLine("Menu de Metas:");
            Console.WriteLine("  1. Criar uma nova meta");
            Console.WriteLine("  2. Listar metas");
            Console.WriteLine("  3. Registrar um evento");
            Console.WriteLine("  4. Mostrar pontuacao");
            Console.WriteLine("  5. Salvar metas");
            Console.WriteLine("  6. Carregar metas");
            Console.WriteLine("  7. Sair");

            Console.Write("Escolha uma opcao: ");
            string choice = Console.ReadLine();

            Console.WriteLine();
            switch (choice)
            {
                case "1":
                    CriarMeta();
                    break;
                case "2":
                    ListarMetas();
                    break;
                case "3":
                    RegistrarEvento();
                    break;
                case "4":
                    Console.WriteLine($"Voce tem {_pontuacao} pontos.");
                    Console.WriteLine($"Nivel atual: {_pontuacao / 1000 + 1}");
                    break;
                case "5":
                    SalvarMetas();
                    break;
                case "6":
                    CarregarMetas();
                    break;
                case "7":
                    executando = false;
                    break;
                default:
                    Console.WriteLine("Opcao invalida.");
                    break;
            }
        }
    }

    private void CriarMeta()
    {
        Console.WriteLine("Tipos de metas:");
        Console.WriteLine("  1. Meta simples");
        Console.WriteLine("  2. Meta eterna");
        Console.WriteLine("  3. Meta de lista de tarefas");
        Console.Write("Qual tipo voce deseja criar? ");

        string tipoMeta = Console.ReadLine();
        Console.Write("Qual o nome da meta? ");
        string name = Console.ReadLine();
        Console.Write("Qual a descricao da meta? ");
        string description = Console.ReadLine();
        Console.Write("Quantos pontos ela vale? ");
        int points = ReadInt();

        if (tipoMeta == "1")
        {
            _metas.Add(new MetaSimples(name, description, points));
        }
        else if (tipoMeta == "2")
        {
            _metas.Add(new MetaEterna(name, description, points));
        }
        else if (tipoMeta == "3")
        {
            Console.Write("Quantas vezes ela precisa ser concluida? ");
            int target = ReadInt();
            Console.Write("Qual sera o bonus ao concluir? ");
            int bonus = ReadInt();
            _metas.Add(new MetaListaVerificacao(name, description, points, target, bonus));
        }
        else
        {
            Console.WriteLine("Tipo invalido.");
        }
    }

    private void ListarMetas()
    {
        Console.WriteLine("Estas sao suas metas:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhes()}");
        }
    }

    private void RegistrarEvento()
    {
        ListarMetas();
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nao existem metas para registrar.");
            return;
        }

        Console.Write("Qual meta voce concluiu? ");
        int index = ReadInt() - 1;

        if (index < 0 || index >= _metas.Count)
        {
            Console.WriteLine("Numero de meta invalido.");
            return;
        }

        int pontosGanhos = _metas[index].RegistrarEvento();
        if (pontosGanhos == 0)
        {
            Console.WriteLine("Esta meta ja esta concluida.");
            return;
        }

        int nivelAnterior = _pontuacao / 1000 + 1;
        _pontuacao += pontosGanhos;
        int nivelAtual = _pontuacao / 1000 + 1;

        Console.WriteLine($"Parabens! Voce ganhou {pontosGanhos} pontos!");
        Console.WriteLine($"Voce agora tem {_pontuacao} pontos.");

        if (nivelAtual > nivelAnterior)
        {
            Console.WriteLine("********************************");
            Console.WriteLine($"Nivel {nivelAtual} alcancado!");
            Console.WriteLine("********************************");
        }
    }

    private void SalvarMetas()
    {
        Console.Write("Qual o nome do arquivo? ");
        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_pontuacao);
            foreach (Meta meta in _metas)
            {
                writer.WriteLine(meta.ObterRepresentacaoTexto());
            }
        }

        Console.WriteLine("Metas salvas com sucesso.");
    }

    private void CarregarMetas()
    {
        Console.Write("Qual o nome do arquivo? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("Arquivo nao encontrado.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _metas = new List<Meta>();
        _pontuacao = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(":");
            string type = parts[0];

            if (type == "MetaSimples")
            {
                _metas.Add(new MetaSimples(parts[1], parts[2], int.Parse(parts[3]),
                    bool.Parse(parts[4])));
            }
            else if (type == "MetaEterna")
            {
                _metas.Add(new MetaEterna(parts[1], parts[2], int.Parse(parts[3])));
            }
            else if (type == "MetaListaVerificacao")
            {
                _metas.Add(new MetaListaVerificacao(parts[1], parts[2], int.Parse(parts[3]),
                    int.Parse(parts[5]), int.Parse(parts[4]), int.Parse(parts[6])));
            }
        }

        Console.WriteLine("Metas carregadas com sucesso.");
    }

    private int ReadInt()
    {
        int value;
        while (!int.TryParse(Console.ReadLine(), out value) || value < 0)
        {
            Console.Write("Digite um numero valido: ");
        }
        return value;
    }
}
