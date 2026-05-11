using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio;

namespace ControleDeMedicamentos.ConsoleApp.Infraestrutura;

public class RepositorioFuncionario : RepositorioBase<Funcionario>
{
    public RepositorioFuncionario(ContextoJson contexto) : base(contexto) { }
    protected override List<Funcionario> CarregarRegistros()
    {
        return contexto.Funcionarios;
    }
}
