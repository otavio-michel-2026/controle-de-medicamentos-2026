using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

namespace ControleDeMedicamentos.ConsoleApp.ModuloFuncionario;

public class RepositorioFuncionario : RepositorioBase<Funcionario>
{
    public RepositorioFuncionario(ContextoJson contexto) : base(contexto) { }
    protected override List<Funcionario> CarregarRegistros()
    {
        return contexto.Funcionarios;
    }
}
