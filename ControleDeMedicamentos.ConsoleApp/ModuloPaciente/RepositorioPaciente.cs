using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

namespace ControleDeMedicamentos.ConsoleApp.ModuloPaciente;

public class RepositorioPaciente : RepositorioBase<Paciente>
{
    public RepositorioPaciente(ContextoJson contexto) : base(contexto) { }
    protected override List<Paciente> CarregarRegistros()
    {
        return contexto.Pacientes;
    }
}