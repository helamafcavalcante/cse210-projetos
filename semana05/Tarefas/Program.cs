using System;

class Program
{
    static void Main(string[] args)
    {
        Tarefa tarefa = new Tarefa("Samuel Silva", "Multiplicação");
        Console.WriteLine(tarefa.ObterResumo());
        Console.WriteLine();

        TarefaDeMatematica tarefaDeMatematica = new TarefaDeMatematica("Roberto Rodriguez", "Frações", "7.3", "8-19");
        Console.WriteLine(tarefaDeMatematica.ObterResumo());
        Console.WriteLine(tarefaDeMatematica.ObterListaDeTarefas());
        Console.WriteLine();

        TarefaDeRedacao tarefaDeRedacao = new TarefaDeRedacao("Maria Antunes", "História da Europa", "As Causas da Segunda Guerra Mundial");
        Console.WriteLine(tarefaDeRedacao.ObterResumo());
        Console.WriteLine(tarefaDeRedacao.ObterInformacoesDaRedacao());
    }
}