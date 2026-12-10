public class Ciclismo : Atividade
{
    private readonly double _velocidadeKmPorHora;

    public Ciclismo(DateTime data, double duracaoMinutos, double velocidadeKmPorHora)
        : base(data, duracaoMinutos)
    {
        _velocidadeKmPorHora = velocidadeKmPorHora;
    }

    public override double ObterDistancia()
    {
        return _velocidadeKmPorHora * ObterDuracaoMinutos() / 60;
    }

    public override double ObterVelocidade()
    {
        return _velocidadeKmPorHora;
    }

    public override double ObterRitmo()
    {
        return 60 / ObterVelocidade();
    }

    protected override string ObterNome()
    {
        return "Ciclismo";
    }
}
