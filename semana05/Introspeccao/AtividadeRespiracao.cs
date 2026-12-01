public class AtividadeRespiracao : Atividade
{
    public AtividadeRespiracao()
        : base(
            "Atividade de respiração",
            "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();
        ExibirPreparacao();

        int duracaoRestante = ObterDuracao();
        bool inspirar = true;

        while (duracaoRestante > 0)
        {
            int segundos = Math.Min(4, duracaoRestante);
            if (inspirar)
            {
                ExibirInspire();
            }
            else
            {
                ExibirExpire();
            }

            ExibirContagem(segundos);
            duracaoRestante -= segundos;
            inspirar = !inspirar;
        }

        ExibirMensagemFinal();
    }

    public void ExibirInspire()
    {
        Console.WriteLine("Inspire...");
    }

    public void ExibirExpire()
    {
        Console.WriteLine("Expire...");
    }
}
