public abstract class Meta
{
    private string _nomeCurto;
    private string _descricao;
    private int _pontos;
    private bool _concluida;

    public Meta(string nomeCurto, string descricao, int pontos)
    {
        _nomeCurto = nomeCurto;
        _descricao = descricao;
        _pontos = pontos;
        _concluida = false;
    }

    public string NomeCurto => _nomeCurto;
    public string Descricao => _descricao;
    public int Pontos => _pontos;
    public bool EstaConcluida => _concluida;

    protected void MarcarComoConcluida()
    {
        _concluida = true;
    }

    public abstract int RegistrarEvento();
    public abstract string ObterDetalhes();
    public abstract string ObterRepresentacaoTexto();
}
