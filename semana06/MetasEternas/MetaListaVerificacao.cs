public class MetaListaVerificacao : Meta
{
    private int _quantidadeConcluida;
    private int _quantidadeNecessaria;
    private int _bonus;

    public MetaListaVerificacao(string nomeCurto, string descricao, int pontos,
        int quantidadeNecessaria, int bonus)
        : base(nomeCurto, descricao, pontos)
    {
        _quantidadeNecessaria = quantidadeNecessaria;
        _bonus = bonus;
        _quantidadeConcluida = 0;
    }

    public MetaListaVerificacao(string nomeCurto, string descricao, int pontos,
        int quantidadeNecessaria, int bonus, int quantidadeConcluida)
        : base(nomeCurto, descricao, pontos)
    {
        _quantidadeNecessaria = quantidadeNecessaria;
        _bonus = bonus;
        _quantidadeConcluida = quantidadeConcluida;

        if (_quantidadeConcluida >= _quantidadeNecessaria)
        {
            _quantidadeConcluida = _quantidadeNecessaria;
            MarcarComoConcluida();
        }
    }

    public override int RegistrarEvento()
    {
        if (EstaConcluida)
        {
            return 0;
        }

        _quantidadeConcluida++;

        int pontosGanhos = Pontos;
        if (_quantidadeConcluida >= _quantidadeNecessaria)
        {
            MarcarComoConcluida();
            pontosGanhos += _bonus;
        }

        return pontosGanhos;
    }

    public override string ObterDetalhes()
    {
        string caixa = EstaConcluida ? "[X]" : "[ ]";
        return $"{caixa} {NomeCurto} ({Descricao}) -- Concluida {_quantidadeConcluida}/{_quantidadeNecessaria} vezes";
    }

    public override string ObterRepresentacaoTexto()
    {
        return $"MetaListaVerificacao:{NomeCurto}:{Descricao}:{Pontos}:{_bonus}:{_quantidadeNecessaria}:{_quantidadeConcluida}";
    }
}
