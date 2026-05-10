using System.Text;
using System.Text.Json;
using ControleDeMedicamentos.ConsoleApp.Compartilhado;

namespace ControleDeMedicamentos.ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        
        string titulo = "Controle de Medicamentos 2026";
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

        while (true)
        {
            switch (Utilidades.SelecionarOpcao(titulo, opcoes))
            {
                case 0:
                    break;
                case 1:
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
