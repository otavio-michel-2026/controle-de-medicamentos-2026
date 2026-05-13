using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

namespace ControleDeMedicamentos.ConsoleApp.ModuloPaciente;

public class Paciente : EntidadeBase<Paciente>
{
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string CartaoSUS { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;

    public Paciente() { }

    public Paciente(string nome, string telefone, string cartaosus, string cpf)
    {
        Nome = nome;
        Telefone = telefone;
        CartaoSUS = cartaosus;
        CPF = cpf;
    }

    public Paciente(Paciente pacientes) : this(pacientes.Nome, pacientes.Telefone, pacientes.CartaoSUS, pacientes.CPF) { }
    public override void AtualizarEntidade(Paciente pacientes)
    {
        Nome = pacientes.Nome;
        Telefone = pacientes.Telefone;
        CartaoSUS = pacientes.CartaoSUS;
        CPF = pacientes.CPF;
    }

    public override bool EhIgual(Paciente entidade)
    {
        if (Nome != entidade.Nome || Telefone != entidade.Telefone || CartaoSUS != entidade.CartaoSUS || CPF != entidade.CPF)
            return false;
        return true;
    }
}