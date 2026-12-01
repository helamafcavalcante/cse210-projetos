/// O programa exibe ao sair quantas vezes cada atividade foi executada, e o tempo total gasto em cada uma delas.
/// Prompts da reflexão e da listagem, e perguntas da reflexão, não se repetem até que todas as opções de cada conjunto tenham sido usadas

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("Menu de atividades:");
            Console.WriteLine("1. Atividade de respiração");
            Console.WriteLine("2. Atividade de reflexão");
            Console.WriteLine("3. Atividade de listagem");
            Console.WriteLine("4. Sair");
            Console.Write("Escolha uma opção: ");

            string escolha = Console.ReadLine() ?? "";

            switch (escolha)
            {
                case "1":
                {
                    Console.Clear();
                    AtividadeRespiracao atividade = new AtividadeRespiracao();
                    atividade.Executar();
                    break;
                }
                case "2":
                {
                    Console.Clear();
                    AtividadeReflexao atividade = new AtividadeReflexao();
                    atividade.Executar();
                    break;
                }
                case "3":
                {
                    Console.Clear();
                    AtividadeListagem atividade = new AtividadeListagem();
                    atividade.Executar();
                    break;
                }
                case "4":
                    Atividade.ExibirResumoAtividades();
                    return;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.\n");
                    continue;
            }

            Console.WriteLine();
        }
    }
}
