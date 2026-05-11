using System.Text;
using System.Text.Json;
using ControleDeMedicamentos.ConsoleApp.Apresentacao;
using ControleDeMedicamentos.ConsoleApp.Compartilhado;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.Dominio;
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

        IRepositorio<Fornecedor> repositorioFornecedores = new RepositorioFornecedor(contexto);
        ITela<Fornecedor> telaFornecedor = new TelaFornecedor(repositorioFornecedores);
        
        IRepositorio<Paciente> repositorioPaciente = new RepositorioPaciente(contexto);
        ITela<Paciente> telaPaciente = new TelaPaciente(repositorioPaciente);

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
                    break;
                case 3:
                    break;
                case 4:
                    break;
                case 5:
                    return;
            }
        }
    }
}