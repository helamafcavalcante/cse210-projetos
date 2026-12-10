public class Natacao : Atividade
{
    private readonly int _numeroVoltas;

    public Natacao(DateTime data, double duracaoMinutos, int numeroVoltas)
        : base(data, duracaoMinutos)
    {
        _numeroVoltas = numeroVoltas;
    }

    public override double ObterDistancia()
    {
        return _numeroVoltas * 50.0 / 1000.0;
    }

    public override double ObterVelocidade()
    {
        return ObterDistancia() / ObterDuracaoMinutos() * 60;
    }

    public override double ObterRitmo()
    {
        return ObterDuracaoMinutos() / ObterDistancia();
    }

    protected override string ObterNome()
    {
        return "Natacao";
    }
}
