using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

namespace ControleDeMedicamentos.ConsoleApp.ModuloMedicamento;

public class RepositorioMedicamento : RepositorioBase<Medicamento>
{
    public RepositorioMedicamento(ContextoJson contexto) : base(contexto) { }
    protected override List<Medicamento> CarregarRegistros()
    {
        return contexto.Medicamentos;
    }
}
