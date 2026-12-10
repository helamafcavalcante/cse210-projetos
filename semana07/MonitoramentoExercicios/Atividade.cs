using System.Globalization;

public abstract class Atividade
{
    private readonly DateTime _data;
    private readonly double _duracaoMinutos;

    public Atividade(DateTime data, double duracaoMinutos)
    {
        _data = data;
        _duracaoMinutos = duracaoMinutos;
    }

    public abstract double ObterDistancia();
    public abstract double ObterVelocidade();
    public abstract double ObterRitmo();

    public string ObterResumo()
    {
        string data = _data.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        return $"{data} {ObterNome()} ({_duracaoMinutos:0} min): " +
               $"Distancia {_obterDistanciaFormatada()}, " +
               $"Velocidade {ObterVelocidade().ToString("0.0", CultureInfo.InvariantCulture)} km/h, " +
               $"Ritmo: {ObterRitmo().ToString("0.00", CultureInfo.InvariantCulture)} min por km";
    }

    protected abstract string ObterNome();

    protected double ObterDuracaoMinutos()
    {
        return _duracaoMinutos;
    }

    private string _obterDistanciaFormatada()
    {
        return $"{ObterDistancia().ToString("0.0", CultureInfo.InvariantCulture)} km";
    }
}
