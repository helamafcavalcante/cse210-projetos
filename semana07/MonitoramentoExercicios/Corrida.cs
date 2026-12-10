public class Corrida : Atividade
{
    private readonly double _distanciaKm;

    public Corrida(DateTime data, double duracaoMinutos, double distanciaKm)
        : base(data, duracaoMinutos)
    {
        _distanciaKm = distanciaKm;
    }

    public override double ObterDistancia()
    {
        return _distanciaKm;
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
        return "Corrida";
    }
}
