using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio;
using ControleDeMedicamentos.ConsoleApp.Dominio.ModuloEstoque;
using static ControleDeMedicamentos.ConsoleApp.Dominio.ModuloEstoque.RequisicaoSaida;

namespace ControleDeMedicamentos.ConsoleApp.Apresentacao;

public class TelaEstoque
{
    readonly IRepositorioRequisicao repositorioRequisicao;
    readonly IRepositorio<Medicamento> repositorioMedicamento;
    readonly IRepositorio<Funcionario> repositorioFuncionario;
    readonly IRepositorio<Paciente> repositorioPaciente;
    public TelaEstoque(IRepositorioRequisicao repositorioRequisicao, IRepositorio<Medicamento> repositorioMedicamento, IRepositorio<Funcionario> repositorioFuncionario, IRepositorio<Paciente> repositorioPaciente)
    {
        this.repositorioRequisicao = repositorioRequisicao;
        this.repositorioMedicamento = repositorioMedicamento;
        this.repositorioFuncionario = repositorioFuncionario;
        this.repositorioPaciente = repositorioPaciente;
    }
    public void Menu()
    {
        while (true)
        {
            string titulo = "Gerenciar estoque".ColorirString(Cores.Titulo);
            string[] opcoes = ["Nova requisição", "Visualizar requisições de entrada", "Visualizar requisições de saída", "Voltar"];
            switch (Utilidades.SelecionarOpcao(titulo, opcoes))
            {
                case 0:
                    if (!repositorioMedicamento.TemRegistros)
                    {
                        Utilidades.MensagemErro("Adicione pelo menos um medicamento para realizar uma requisição.");
                        break;
                    }
                    Cadastrar();
                    break;
                case 1:
                    VisualizarEntrada();
                    break;
                case 2:
                    VisualizarSaida();
                    break;
                case 3:
                    return;
            }
        }
    }

    public void Cadastrar()
    {
        switch (Utilidades.SelecionarOpcao("Nova requisição".ColorirString(Cores.Titulo), ["Requisição de entrada", "Requisição de saída", "Voltar"]))
        {
            case 0:
                if (!repositorioFuncionario.TemRegistros)
                {
                    Utilidades.MensagemErro("Adicione pelo menos um funcionario para realizar uma requisição de entrada.");
                    break;
                }
                RequisicaoEntrada requisicaoEntrada = ObterDadosValidosEntrada();
                repositorioRequisicao.Adicionar(requisicaoEntrada);
                Console.Clear();
                Console.WriteLine($"{requisicaoEntrada.Id}".ColorirString(Cores.Sucesso));
                Console.WriteLine($"Requisição de entrada realizada com sucesso!");
                Console.WriteLine();
                Utilidades.MensagemEnter();
                break;
            case 1:
                if (!repositorioPaciente.TemRegistros)
                {
                    Utilidades.MensagemErro("Adicione pelo menos um paciente para realizar uma requisição de saída.");
                    break;
                }
                RequisicaoSaida requisicaoSaida = ObterDadosValidosSaida();
                repositorioRequisicao.Adicionar(requisicaoSaida);
                Console.Clear();
                Console.WriteLine($"{requisicaoSaida.Id}".ColorirString(Cores.Sucesso));
                Console.WriteLine($"Requisição de saída realizada com sucesso!");
                Console.WriteLine();
                Utilidades.MensagemEnter();
                break;
            case 2:
                return;
        }
    }

    public void VisualizarEntrada()
    {
        string modelo = "{0, -15} | {1, -10} | {2 , -16} | {3 , -16} | {4 , -36}";

        Console.Clear();
        Console.WriteLine("Requisições de entrada".ColorirString(Cores.Titulo));
        Console.WriteLine(modelo, "Nome", "Quantidade", "Funcionario", "Data", "Id");

        foreach (RequisicaoEntrada re in repositorioRequisicao.RequisicoesEntrada)
            Console.WriteLine(modelo, re.Medicamento.Nome, re.Quantidade, re.Funcionario.Nome, $"{re.Data:dd/MM/yyyy HH:ss}", re.Id);

        Utilidades.MensagemEnter();
    }

    public void VisualizarSaida()
    {
        Console.Clear();
        Console.WriteLine("Requisições de saída".ColorirString(Cores.Titulo));
        Console.WriteLine();
        if (repositorioRequisicao.RequisicoesSaida.Count == 0) Console.WriteLine(" Nenhuma requisição de saída\n");
        else foreach (RequisicaoSaida rs in repositorioRequisicao.RequisicoesSaida)
        {
            string medTexto = rs.Medicamentos.Length == 1 ? "Medicamento" : "Medicamentos";
            Console.WriteLine($"{medTexto} do paciente {rs.Paciente.Nome.ColorirString(Cores.Sucesso)}:");
            foreach (MedQtd mq in rs.Medicamentos)
                Console.WriteLine($" {mq.Quantidade} {mq.Medicamento.Nome}");
            Console.WriteLine($"Realizada em {rs.Data:dd/MM/yyyy HH:ss}\n");
        }
        Utilidades.MensagemEnter();
    }

    public RequisicaoEntrada ObterDadosValidosEntrada()
    {
        return new RequisicaoEntrada(ObterMedicamentoValido(), ObterQuantidadeValida(), ObterFuncionario());
    }

    public RequisicaoSaida ObterDadosValidosSaida()
    {
        Paciente paciente = ObterPaciente();
        List<MedQtd> medicamentos = [];
        string modelo = "{0, -15} | {1, -2}";

        while (true)
        {

            Console.Clear();
            Console.WriteLine("Requisição de saída - Medicamentos".ColorirString(Cores.Titulo));
            Console.WriteLine(modelo, "Nome", "N°");

            if (medicamentos.Count == 0)
                Console.WriteLine("Nenhum medicamento adicionado");
            else
            {
                Console.WriteLine(modelo, "Medicamento", "Quantidade");
                foreach (MedQtd mq in medicamentos)
                    Console.WriteLine(modelo, mq.Medicamento.Nome, mq.Quantidade);
            }
            Console.WriteLine("N Adicionar medicamento | R Remover medicamento | ↲ Confirmar seleção".ColorirString(Cores.Titulo));

            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.N:
                    Medicamento medicamento = ObterMedicamentoValido(medicamentos.Select(mq => mq.Medicamento).ToList());
                    int quantidade = ObterQuantidadeValida();
                    if (medicamento.Quantidade < quantidade)
                    {
                        Utilidades.MensagemErro("Não tem estoque suficente para requisitar essa quantiade desse medicamento.");
                        continue;
                    }
                    medicamentos.Add(new MedQtd(medicamento, quantidade));
                    break;
                case ConsoleKey.R:
                    if (medicamentos.Count == 0)
                    {
                        Utilidades.MensagemErro("Nenhum medicamento para remover.");
                        continue;
                    }
                    string[] opcoes = medicamentos.Select(mq => $"{mq.Quantidade} {mq.Medicamento.Nome}").ToArray();
                    var item = medicamentos[Utilidades.SelecionarOpcao("Selecionar item para remover", opcoes)];
                    medicamentos.Remove(item);
                    break;
                case ConsoleKey.Enter:
                    if (medicamentos.Count == 0)
                    {
                        Utilidades.MensagemErro("Adicione pelo menos um medicamento.");
                        continue;
                    }
                    return new RequisicaoSaida(paciente, medicamentos.ToArray());
            }

        }
    }

    public Medicamento ObterMedicamentoValido(List<Medicamento>? medicamentosIgnorados = null)
    {
        string titulo = $"Selecionar medicamento".ColorirString(Cores.Titulo);
        var medicamentos = repositorioMedicamento.ObterTodosExceto(medicamentosIgnorados);
        string[] opcoes = medicamentos.Select(m => $"{m.Nome}, ID: {m.Id}").ToArray();
        return medicamentos[Utilidades.SelecionarOpcao(titulo, opcoes)];
    }

    public Funcionario ObterFuncionario()
    {
        string titulo = $"Selecionar funcionario".ColorirString(Cores.Titulo);
        string[] opcoes = repositorioFuncionario.Registros.Select(f => $"{f.Nome}, ID: {f.Id}").ToArray();
        return repositorioFuncionario.Registros[Utilidades.SelecionarOpcao(titulo, opcoes)];
    }

    public Paciente ObterPaciente()
    {
        string titulo = $"Selecionar paciente".ColorirString(Cores.Titulo);
        string[] opcoes = repositorioPaciente.Registros.Select(f => $"{f.Nome}, ID: {f.Id}").ToArray();
        return repositorioPaciente.Registros[Utilidades.SelecionarOpcao(titulo, opcoes)];
    }
    public static int ObterQuantidadeValida()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Digite a quantidade do medicamento");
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
}
