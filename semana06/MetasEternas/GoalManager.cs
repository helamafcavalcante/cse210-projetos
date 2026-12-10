using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals = new List<Goal>();
    private int _score;

    public GoalManager()
    {
        _goals.Add(new EternalGoal(
            "Ir para a academia",
            "Treinar na academia",
            200));

        _goals.Add(new EternalGoal(
            "Ler as escrituras",
            "Dedicar tempo para ler as escrituras",
            200));

        _goals.Add(new EternalGoal(
            "Estudar",
            "Dedicar tempo aos estudos",
            200));

        _goals.Add(new SimpleGoal(
            "Participar de uma maratona",
            "Participar de uma maratona completa",
            500));

        _goals.Add(new SimpleGoal(
            "Viajar internacionalmente",
            "Realizar uma viagem internacional",
            500));

        _goals.Add(new SimpleGoal(
            "Se formar na faculdade",
            "Concluir o curso e receber o diploma",
            500));
    }

    public void Start()
    {
        bool running = true;

        while (running)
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
                    CreateGoal();
                    break;
                case "2":
                    ListGoals();
                    break;
                case "3":
                    RecordEvent();
                    break;
                case "4":
                    Console.WriteLine($"Voce tem {_score} pontos.");
                    Console.WriteLine($"Nivel atual: {_score / 1000 + 1}");
                    break;
                case "5":
                    SaveGoals();
                    break;
                case "6":
                    LoadGoals();
                    break;
                case "7":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Opcao invalida.");
                    break;
            }
        }
    }

    private void CreateGoal()
    {
        Console.WriteLine("Tipos de metas:");
        Console.WriteLine("  1. Meta simples");
        Console.WriteLine("  2. Meta eterna");
        Console.WriteLine("  3. Meta de lista de tarefas");
        Console.Write("Qual tipo voce deseja criar? ");

        string goalType = Console.ReadLine();
        Console.Write("Qual o nome da meta? ");
        string name = Console.ReadLine();
        Console.Write("Qual a descricao da meta? ");
        string description = Console.ReadLine();
        Console.Write("Quantos pontos ela vale? ");
        int points = ReadInt();

        if (goalType == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (goalType == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (goalType == "3")
        {
            Console.Write("Quantas vezes ela precisa ser concluida? ");
            int target = ReadInt();
            Console.Write("Qual sera o bonus ao concluir? ");
            int bonus = ReadInt();
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else
        {
            Console.WriteLine("Tipo invalido.");
        }
    }

    private void ListGoals()
    {
        Console.WriteLine("Estas sao suas metas:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    private void RecordEvent()
    {
        ListGoals();
        if (_goals.Count == 0)
        {
            Console.WriteLine("Nao existem metas para registrar.");
            return;
        }

        Console.Write("Qual meta voce concluiu? ");
        int index = ReadInt() - 1;

        if (index < 0 || index >= _goals.Count)
        {
            Console.WriteLine("Numero de meta invalido.");
            return;
        }

        int pointsEarned = _goals[index].RecordEvent();
        if (pointsEarned == 0)
        {
            Console.WriteLine("Esta meta ja esta concluida.");
            return;
        }

        int previousLevel = _score / 1000 + 1;
        _score += pointsEarned;
        int currentLevel = _score / 1000 + 1;

        Console.WriteLine($"Parabens! Voce ganhou {pointsEarned} pontos!");
        Console.WriteLine($"Voce agora tem {_score} pontos.");

        if (currentLevel > previousLevel)
        {
            Console.WriteLine("********************************");
            Console.WriteLine($"Nivel {currentLevel} alcancado!");
            Console.WriteLine("********************************");
        }
    }

    private void SaveGoals()
    {
        Console.Write("Qual o nome do arquivo? ");
        string filename = Console.ReadLine();

        using (StreamWriter writer = new StreamWriter(filename))
        {
            writer.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                writer.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine("Metas salvas com sucesso.");
    }

    private void LoadGoals()
    {
        Console.Write("Qual o nome do arquivo? ");
        string filename = Console.ReadLine();

        if (!File.Exists(filename))
        {
            Console.WriteLine("Arquivo nao encontrado.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        _goals = new List<Goal>();
        _score = int.Parse(lines[0]);

        for (int i = 1; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split(":");
            string type = parts[0];

            if (type == "SimpleGoal")
            {
                _goals.Add(new SimpleGoal(parts[1], parts[2], int.Parse(parts[3]),
                    bool.Parse(parts[4])));
            }
            else if (type == "EternalGoal")
            {
                _goals.Add(new EternalGoal(parts[1], parts[2], int.Parse(parts[3])));
            }
            else if (type == "ChecklistGoal")
            {
                _goals.Add(new ChecklistGoal(parts[1], parts[2], int.Parse(parts[3]),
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
