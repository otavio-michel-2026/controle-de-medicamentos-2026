using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio;

namespace ControleDeMedicamentos.ConsoleApp.Infraestrutura;

public class RepositorioMedicamento : RepositorioBase<Medicamento>
{
    public RepositorioMedicamento(ContextoJson contexto) : base(contexto) { }
    protected override List<Medicamento> CarregarRegistros()
    {
        return contexto.Medicamentos;
    }
}
