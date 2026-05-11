using System.Text.RegularExpressions;
using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio;

namespace ControleDeMedicamentos.ConsoleApp.Apresentacao;

public class TelaPaciente : TelaBase<Paciente>
{
    public TelaPaciente(IRepositorio<Paciente> repositorio) : base("paciente", "pacientes", repositorio) { }

    public override void Visualizar()
    {
        string modelo = "{0, -15} | {1, -15} | {2, 15} | {3, 11} | {4, 36}";
        Console.Clear();
        Console.WriteLine(tituloPlural.Capitalizar().ColorirString(Cores.Titulo));
        Console.WriteLine(modelo, "Nome", "Telefone", "CartaoSUS", "CPF", "Id");

        foreach (Paciente p in repositorio.Registros)
            Console.WriteLine(modelo, p.Nome, p.Telefone, p.CartaoSUS, p.CPF, p.Id);
        Utilidades.MensagemEnter();
    }

    public override Paciente Selecionar(string? titulo = null, List<Paciente>? entidadesIgnoradas = null)
    {
        titulo ??= $"Selecionar {tituloSingular}".ColorirString(Cores.Titulo);
        var pacientes = repositorio.ObterTodosExceto(entidadesIgnoradas);
        string[] opcoes = pacientes.Select(f => $"{f.Nome}, ID: {f.Id}").ToArray();
        return pacientes[Utilidades.SelecionarOpcao(titulo, opcoes)];
    }

    protected override bool MenuEditar(string titulo, Paciente paciente)
    {
        Paciente pacienteEditado = new(paciente);
        string[] opcoes = ["Nome", "Telefone", "CartaoSUS", "CPF", ""];
        while (true)
        {
            opcoes[4] = pacienteEditado.EhIgual(paciente) ? "Voltar" : "Confirmar edição";
            switch (Utilidades.SelecionarOpcao(titulo, opcoes))
            {
                case 0:
                    pacienteEditado.Nome = ObterNomeValido();
                    break;
                case 1:
                    pacienteEditado.Telefone = ObterTelefoneValido();
                    break;
                case 2:
                    pacienteEditado.CartaoSUS = ObterCartaoSUSValido([paciente]);
                    break;
                case 3:
                    pacienteEditado.CPF = ObterCPFValido([paciente]);
                    break;
                case 4:
                    if (pacienteEditado.EhIgual(paciente))
                        return false;
                    repositorio.Editar(paciente.Id, pacienteEditado);
                    return true;
            }
        }
    }
    private string ObterCPFValido(List<Paciente>? entidadesIgnoradas = null)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o CPF do paciente");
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
                Utilidades.MensagemErro("Um paciente já tem esse CPF.");
                continue;
            }

            return cpf;
        }
    }
    private string ObterCartaoSUSValido(List<Paciente>? entidadesIgnoradas = null)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o cartao do SUS do paciente");
            Console.Write("> ");
            string? cartaosus = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(cartaosus))
            {
                Utilidades.MensagemErro("O cartao do SUS é obrigatório.");
                continue;
            }

            if (cartaosus.Length != 15 || !cartaosus.All(char.IsDigit))
            {
                Utilidades.MensagemErro("O cartao do SUS deve conter 15 números.");
                continue;
            }

            if (repositorio.ObterTodosExceto(entidadesIgnoradas).Any(f => f.CartaoSUS == cartaosus))
            {
                Utilidades.MensagemErro("Um paciente já tem esse cartao do SUS.");
                continue;
            }

            return cartaosus;
        }
    }
    private string ObterTelefoneValido()
    {
        string padrao = @"^\(\d{2}\)\s(9?\d{4})-\d{4}$";

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o telefone do paciente (XX) XXXX-XXXX ou (XX) 9XXXX-XXXX)");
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
            Console.WriteLine("Digite o nome do paciente");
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
    protected override Paciente ObterDadosValidos()
    {
        return new Paciente(ObterNomeValido(), ObterTelefoneValido(), ObterCartaoSUSValido(), ObterCPFValido());
    }
}
