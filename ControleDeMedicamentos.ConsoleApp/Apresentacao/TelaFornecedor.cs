using System.Text.RegularExpressions;
using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio.ModuloFornecedor;

namespace ControleDeMedicamentos.ConsoleApp.Apresentacao;

public class TelaFornecedor : TelaBase<Fornecedor>
{
    public TelaFornecedor(IRepositorio<Fornecedor> repositorio) : base("fornecedor", "fornecedores", repositorio) { }

    public override void Visualizar()
    {
        string modelo = "{0, -15} | {1, -15} | {2 , -14} | {3, -36}";

        Console.Clear();
        Console.WriteLine(tituloPlural.Capitalizar().ColorirString(Cores.Titulo));
        Console.WriteLine(modelo, "Nome", "Telefone", "CNPJ", "Id");

        foreach (Fornecedor f in repositorio.Registros)
            Console.WriteLine(modelo, f.Nome, f.Telefone, f.CNPJ, f.Id);
        Utilidades.MensagemEnter();

    }

    public override Fornecedor Selecionar(string? titulo = null, List<Fornecedor>? entidadesIgnoradas = null)
    {
        titulo ??= $"Selecionar {tituloSingular}".ColorirString(Cores.Titulo);
        var fornecedores = repositorio.ObterTodosExceto(entidadesIgnoradas);
        string[] opcoes = fornecedores.Select(f => $"{f.Nome}, ID: {f.Id}").ToArray();
        return fornecedores[Utilidades.SelecionarOpcao(titulo, opcoes)];
    }

    protected override bool MenuEditar(string titulo, Fornecedor fornecedor)
    {
        Fornecedor fornecedorEditado = new(fornecedor);
        string[] opcoes = ["Nome", "Telefone", "CNPJ", ""];
        while (true)
        {
            opcoes[3] = fornecedorEditado.EhIgual(fornecedor) ? "Voltar" : "Confirmar edição";
            switch (Utilidades.SelecionarOpcao(titulo, opcoes))
            {
                case 0:
                    fornecedorEditado.Nome = ObterNomeValido();
                    break;
                case 1:
                    fornecedorEditado.Telefone = ObterTelefoneValido();
                    break;
                case 2:
                    fornecedorEditado.CNPJ = ObterCnpjValido([fornecedor]);
                    break;
                case 3:
                    if (fornecedorEditado.EhIgual(fornecedor))
                        return false;
                    repositorio.Editar(fornecedor.Id, fornecedorEditado);
                    return true;
            }
        }

    }

    protected override Fornecedor ObterDadosValidos()
    {
        return new Fornecedor(ObterNomeValido(), ObterTelefoneValido(), ObterCnpjValido());
    }

    public static string ObterNomeValido()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o nome do fornecedor");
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

    public static string ObterTelefoneValido()
    {
        string padrao = @"^\(\d{2}\)\s(9?\d{4})-\d{4}$";

        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o telefone do fornecedor ((XX) XXXX-XXXX ou (XX) 9XXXX-XXXX)");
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

    public string ObterCnpjValido(List<Fornecedor>? entidadesIgnoradas = null)
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o CNPJ do fornecedor");
            Console.Write("> ");
            string? cnpj = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(cnpj))
            {
                Utilidades.MensagemErro("O CNPJ é obrigatório.");
                continue;
            }

            if (cnpj.Length != 14 || !cnpj.All(char.IsDigit))
            {
                Utilidades.MensagemErro("O CNPJ deve conter 14 números.");
                continue;
            }

            if (repositorio.ObterTodosExceto(entidadesIgnoradas).Any(f => f.CNPJ == cnpj))
            {
                Utilidades.MensagemErro("Um fornecedor já tem esse CNPJ.");
                continue;
            }

            return cnpj;
        }
    }
}
