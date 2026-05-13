using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

namespace ControleDeMedicamentos.ConsoleApp.ModuloFuncionario;

public class Funcionario : EntidadeBase<Funcionario>
{
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string CPF { get; set; } = string.Empty;

    public Funcionario() { }
    
    public Funcionario(string nome, string telefone, string cpf)
    {
        Nome = nome;
        Telefone = telefone;
        CPF = cpf;
    }

    public Funcionario(Funcionario funcionarios) : this(funcionarios.Nome, funcionarios.Telefone, funcionarios.CPF) { }
    public override void AtualizarEntidade(Funcionario funcionarios)
    {
        Nome = funcionarios.Nome;
        Telefone = funcionarios.Telefone;
        CPF = funcionarios.CPF;
    }
    public override bool EhIgual(Funcionario entidade)
    {
        if (Nome != entidade.Nome || Telefone != entidade.Telefone || CPF != entidade.CPF)
            return false;
        return true;
    }
}
