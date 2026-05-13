using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

namespace ControleDeMedicamentos.ConsoleApp.ModuloEstoque;

public class RepositorioRequisicao : RepositorioBase<Requisicao>, IRepositorioRequisicao
{
    public RepositorioRequisicao(ContextoJson contexto) : base(contexto) { }
    public List<RequisicaoEntrada> RequisicoesEntrada => Registros.OfType<RequisicaoEntrada>().ToList();
    public List<RequisicaoSaida> RequisicoesSaida => Registros.OfType<RequisicaoSaida>().ToList();

    protected override List<Requisicao> CarregarRegistros()
    {
        return contexto.Requisicoes;
    }
}
