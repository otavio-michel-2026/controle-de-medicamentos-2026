using System;
using System.Text.RegularExpressions;
using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio;

namespace ControleDeMedicamentos.ConsoleApp.Apresentacao;

public class TelaFuncionario : TelaBase<Funcionario>
{
    public TelaFuncionario(IRepositorio<Funcionario> repositorio) : base("Funcionario", "funcionarios", repositorio) { }
    public override Funcionario Selecionar(string? titulo = null, List<Funcionario>? entidadesIgnoradas = null)
    {
        titulo ??= $"Selecionar {tituloSingular}".ColorirString(Cores.Titulo);
        var funcionarios = repositorio.ObterTodosExceto(entidadesIgnoradas);
        string[] opcoes = funcionarios.Select(f => $"{f.Nome}, ID: {f.Id}").ToArray();
        return funcionarios[Utilidades.SelecionarOpcao(titulo, opcoes)];
    }
    public override void Visualizar()
    {
        string modelo = "{0, -15} | {1, -15} | {2 , -11} | {3, -36}";

        Console.Clear();
        Console.WriteLine(tituloPlural.Capitalizar().ColorirString(Cores.Titulo));
        Console.WriteLine(modelo, "Nome", "Telefone", "CPF", "Id");

        foreach (Funcionario f in repositorio.Registros)
            Console.WriteLine(modelo, f.Nome, f.Telefone, f.CPF, f.Id);
        Utilidades.MensagemEnter();
    }
    protected override bool MenuEditar(string titulo, Funcionario funcionario)
    {
        Funcionario funcionarioEditado = new(funcionario);
        string[] opcoes = ["Nome", "Telefone", "CPF", ""];
        while (true)
        {
            opcoes[3] = funcionarioEditado.EhIgual(funcionario) ? "Voltar" : "Confirmar edição";
            switch (Utilidades.SelecionarOpcao(titulo, opcoes))
            {
                case 0:
                    funcionarioEditado.Nome = ObterNomeValido();
                    break;
                case 1:
                    funcionarioEditado.Telefone = ObterTelefoneValido();
                    break;
                case 2:
                    funcionarioEditado.CPF = ObterCPFValido([funcionario]);
                    break;
                case 3:
                    if (funcionarioEditado.EhIgual(funcionario))
                        return false;
                    repositorio.Editar(funcionario.Id, funcionarioEditado);
                    return true;
            }
        }
    }
    private string ObterCPFValido(List<Funcionario>? entidadesIgnoradas = null)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o CPF do funcionario");
            Console.Write("> ");
            string? cpf = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(cpf))
            {
                Utilidades.MensagemErro("O CPF é obrigatório.");
                continue;
            }

            if (cpf.Length != 11 || !cpf.All(char.IsDigit))
            {
                Utilidades.MensagemErro("O CPF deve conter 11 números.");
                continue;
            }

            if (repositorio.ObterTodosExceto(entidadesIgnoradas).Any(f => f.CPF == cpf))
            {
                Utilidades.MensagemErro("Um funcionario já tem esse CPF.");
                continue;
            }

            return cpf;
        }
    }
    private string ObterTelefoneValido()
    {
        string padrao = @"^\(\d{2}\)\s(9?\d{4})-\d{4}$";

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o telefone do funcionario (XX) XXXX-XXXX ou (XX) 9XXXX-XXXX)");
            Console.Write("> ");
            string? telefone = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(telefone))
            {
                Utilidades.MensagemErro("O telefone é obrigatório.");
                continue;
            }
            if (!Regex.IsMatch(telefone, padrao))
            {
                Utilidades.MensagemErro("O telefone deve estar no formato (XX) XXXX-XXXX ou (XX) 9XXXX-XXXX.");
                continue;
            }
            return telefone;
        }
    }
    private string ObterNomeValido()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o nome do funcionario");
            Console.Write("> ");
            string? nome = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome))
            {
                Utilidades.MensagemErro("O nome é obrigatório.");
                continue;
            }

            if (nome.Length < 3)
            {
                Utilidades.MensagemErro("O nome deve ter pelo menos 3 letras.");
                continue;
            }

            if (nome.Length > 100)
            {
                Utilidades.MensagemErro("O nome deve ter no máximo 100 letras.");
                continue;
            }

            return nome;
        }
    }

    protected override Funcionario ObterDadosValidos()
    {
        return new Funcionario(ObterNomeValido(), ObterTelefoneValido(), ObterCPFValido());
    }
}
