using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio;
using ControleDeMedicamentos.ConsoleApp.Dominio.ModuloFornecedor;

namespace ControleDeMedicamentos.ConsoleApp.Apresentacao;

public class TelaMedicamento : TelaBase<Medicamento>
{
    IRepositorio<Fornecedor> repositorioFornecedor;
    public TelaMedicamento(IRepositorio<Medicamento> repositorioMedicamento, IRepositorio<Fornecedor> repositorioFornecedor) : base("medicamento", "medicamentos", repositorioMedicamento)
    {
        this.repositorioFornecedor = repositorioFornecedor;
    }

    public override void Cadastrar()
    {
        if (!repositorioFornecedor.TemRegistros)
        {
            Utilidades.MensagemErro("Adicione pelo menos um fornecedor para cadastrar um medicamento.");
            return;
        }
        base.Cadastrar();
    }
    public override void Visualizar()
    {
        string modelo = "{0, -15} | {1, -25} | {2 , -2} | {3 , -15} | {4, -36}";

        Console.Clear();
        Console.WriteLine(tituloPlural.Capitalizar().ColorirString(Cores.Titulo));
        Console.WriteLine(modelo, "Nome", "Descricao", "N°", "Fornecedor", "Id");

        foreach (Medicamento m in repositorio.Registros)
            Console.WriteLine(modelo, m.Nome, m.Descricao, m.EmFalta ? $"{m.Quantidade}".ColorirString(Cores.Aviso) : m.Quantidade, m.Fornecedor.Nome, m.Id);

        Utilidades.MensagemEnter();
    }

    public override Medicamento Selecionar(string? titulo = null, List<Medicamento>? entidadesIgnoradas = null)
    {
        titulo ??= $"Selecionar {tituloSingular}".ColorirString(Cores.Titulo);
        var medicamentos = repositorio.ObterTodosExceto(entidadesIgnoradas);
        string[] opcoes = medicamentos.Select(m => $"{m.Nome}, ID: {m.Id}").ToArray();
        return medicamentos[Utilidades.SelecionarOpcao(titulo, opcoes)];
    }

    protected override bool MenuEditar(string titulo, Medicamento medicamento)
    {
        Medicamento medicamentoEditado = new(medicamento);
        string[] opcoes = ["Nome", "Descrição", "Quantidade", "Fornecedor", ""];
        while (true)
        {
            opcoes[4] = medicamentoEditado.EhIgual(medicamento) ? "Voltar" : "Confirmar edição";
            switch (Utilidades.SelecionarOpcao(titulo, opcoes))
            {
                case 0:
                    medicamentoEditado.Nome = ObterNomeValido();
                    break;
                case 1:
                    medicamentoEditado.Descricao = ObterDescricaoValida();
                    break;
                case 2:
                    medicamentoEditado.Quantidade = ObterQuantidadeValida();
                    break;
                case 3:
                    medicamentoEditado.Fornecedor = ObterFornecedor();
                    break;
                case 4:
                    if (medicamentoEditado.EhIgual(medicamento))
                        return false;
                    repositorio.Editar(medicamento.Id, medicamentoEditado);
                    return true;
            }
        }
    }

    protected override Medicamento ObterDadosValidos()
    {
        string nome = ObterNomeValido();
        string descricao = ObterDescricaoValida();
        int quantiade = ObterQuantidadeValida();
        Fornecedor fornecedor = ObterFornecedor();

        Medicamento medicamento = new(nome, descricao, quantiade, fornecedor);
        fornecedor.AdicionarMedicamento(medicamento);

        return medicamento;
    }

    public static string ObterNomeValido()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite o nome do medicamento");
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
    public static string ObterDescricaoValida()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite a descrição do medicamento");
            Console.Write("> ");
            string? nome = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nome))
            {
                Utilidades.MensagemErro("A descrição é obrigatória.");
                continue;
            }

            if (nome.Length < 5)
            {
                Utilidades.MensagemErro("A descrição deve ter pelo menos 5 letras.");
                continue;
            }

            if (nome.Length > 255)
            {
                Utilidades.MensagemErro("A descrição deve ter no máximo 255 letras.");
                continue;
            }

            return nome;
        }
    }
    public static int ObterQuantidadeValida()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite a quantidade em estoque do medicamento");
            Console.Write("> ");
            string? quantidadeString = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(quantidadeString))
            {
                Utilidades.MensagemErro("A quantiade é obrigatória.");
                continue;
            }

            if (int.TryParse(quantidadeString, out int quantidade) && quantidade > 0)
                return quantidade;
            else
                Utilidades.MensagemErro("A quantiade deve ser um número positvo.");
        }
    }
    public Fornecedor ObterFornecedor()
    {
        string titulo = $"Selecionar fornecedor".ColorirString(Cores.Titulo);
        var fornecedores = repositorioFornecedor.Registros;
        string[] opcoes = fornecedores.Select(f => $"{f.Nome}, ID: {f.Id}").ToArray();
        return fornecedores[Utilidades.SelecionarOpcao(titulo, opcoes)];
    }
}

