using System.Text;
using System.Text.Json;
using ControleDeMedicamentos.ConsoleApp.Apresentacao;
using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio;
using ControleDeMedicamentos.ConsoleApp.Dominio.ModuloEstoque;
using ControleDeMedicamentos.ConsoleApp.Dominio.ModuloFornecedor;
using ControleDeMedicamentos.ConsoleApp.Infraestrutura;

class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;

        string titulo = "Controle de Medicamentos 2026".ColorirString(Cores.Titulo);
        string[] opcoes = ["Gerenciar fornecedores", "Gerenciar pacientes", "Gerenciar medicamentos", "Gerenciar funcionários", "Gerenciar estoque", "Sair"];

        ContextoJson contexto = new();

        try
        {
            contexto.Carregar();
        }
        catch (JsonException)
        {
            Console.WriteLine("Erro".ColorirString(Cores.Erro));
            Console.WriteLine("\nOcorreu um erro ao ler dados salvos:\n JSON em formato inválido");
            Utilidades.MensagemEnter();
            return;
        }
        catch (NotSupportedException)
        {
            Console.WriteLine("Erro".ColorirString(Cores.Erro));
            Console.WriteLine("\nOcorreu um erro ao ler dados salvos:\n Tipo de dado não suportado para desserialização");
            Utilidades.MensagemEnter();
            return;
        }

        IRepositorio<Fornecedor> repositorioFornecedores = new RepositorioFornecedor(contexto);
        ITela<Fornecedor> telaFornecedor = new TelaFornecedor(repositorioFornecedores);

        IRepositorio<Paciente> repositorioPaciente = new RepositorioPaciente(contexto);
        ITela<Paciente> telaPaciente = new TelaPaciente(repositorioPaciente);

        IRepositorio<Medicamento> repositorioMedicamentos = new RepositorioMedicamento(contexto);
        ITela<Medicamento> telaMedicamento = new TelaMedicamento(repositorioMedicamentos, repositorioFornecedores);

        IRepositorio<Funcionario> repositorioFuncionario = new RepositorioFuncionario(contexto);
        ITela<Funcionario> telaFuncionario = new TelaFuncionario(repositorioFuncionario);

        IRepositorioRequisicao repositorioRequisicao = new RepositorioRequisicao(contexto);
        TelaEstoque telaEstoque = new(repositorioRequisicao, repositorioMedicamentos, repositorioFuncionario, repositorioPaciente);

        while (true)
        {
            switch (Utilidades.SelecionarOpcao(titulo, opcoes))
            {
                case 0:
                    telaFornecedor.Menu();
                    break;
                case 1:
                    telaPaciente.Menu();
                    break;
                case 2:
                    telaMedicamento.Menu();
                    break;
                case 3:
                    telaFuncionario.Menu();
                    break;
                case 4:
                    telaEstoque.Menu();
                    break;
                case 5:
                    return;
            }
        }
    }
}