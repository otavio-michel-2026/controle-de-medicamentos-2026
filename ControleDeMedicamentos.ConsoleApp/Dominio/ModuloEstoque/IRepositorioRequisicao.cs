using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

namespace ControleDeMedicamentos.ConsoleApp.Dominio.ModuloEstoque;

public interface IRepositorioRequisicao : IRepositorio<Requisicao>
{
    public List<RequisicaoEntrada> RequisicoesEntrada { get; }
    public List<RequisicaoSaida> RequisicoesSaida { get; }
}
