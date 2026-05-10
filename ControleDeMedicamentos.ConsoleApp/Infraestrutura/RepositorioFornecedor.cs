using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio.ModuloFornecedor;

namespace ControleDeMedicamentos.ConsoleApp.Infraestrutura;

public class RepositorioFornecedor : RepositorioBase<Fornecedor>
{
    public RepositorioFornecedor(ContextoJson contexto) : base(contexto)
    {
    }

    protected override List<Fornecedor> CarregarRegistros()
    {
        return contexto.Fornecedores;
    }
}
