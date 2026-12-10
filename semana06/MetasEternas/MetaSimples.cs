public class MetaSimples : Meta
{
    public MetaSimples(string nomeCurto, string descricao, int pontos)
        : base(nomeCurto, descricao, pontos)
    {
    }

    public MetaSimples(string nomeCurto, string descricao, int pontos, bool concluida)
        : base(nomeCurto, descricao, pontos)
    {
        if (concluida)
        {
            MarcarComoConcluida();
        }
    }

    public override int RegistrarEvento()
    {
        if (EstaConcluida)
        {
            return 0;
        }

        MarcarComoConcluida();
        return Pontos;
    }

    public override string ObterDetalhes()
    {
        string caixa = EstaConcluida ? "[X]" : "[ ]";
        return $"{caixa} {NomeCurto} ({Descricao})";
    }

    public override string ObterRepresentacaoTexto()
    {
        return $"MetaSimples:{NomeCurto}:{Descricao}:{Pontos}:{EstaConcluida}";
    }
}
