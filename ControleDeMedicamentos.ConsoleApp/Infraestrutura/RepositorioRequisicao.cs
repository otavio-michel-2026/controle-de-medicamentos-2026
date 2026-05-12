using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio.ModuloEstoque;

namespace ControleDeMedicamentos.ConsoleApp.Infraestrutura;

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
