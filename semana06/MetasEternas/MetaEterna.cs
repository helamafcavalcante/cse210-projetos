public class MetaEterna : Meta
{
    public MetaEterna(string nomeCurto, string descricao, int pontos)
        : base(nomeCurto, descricao, pontos)
    {
    }

    public override int RegistrarEvento()
    {
        return Pontos;
    }

    public override string ObterDetalhes()
    {
        return $"[ ] {NomeCurto} ({Descricao})";
    }

    public override string ObterRepresentacaoTexto()
    {
        return $"MetaEterna:{NomeCurto}:{Descricao}:{Pontos}";
    }
}
