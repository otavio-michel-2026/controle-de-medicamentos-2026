using System.Text.Json;
using System.Text.Json.Serialization;
using ControleDeMedicamentos.ConsoleApp.ModuloEstoque;
using ControleDeMedicamentos.ConsoleApp.ModuloFornecedor;
using ControleDeMedicamentos.ConsoleApp.ModuloFuncionario;
using ControleDeMedicamentos.ConsoleApp.ModuloMedicamento;
using ControleDeMedicamentos.ConsoleApp.ModuloPaciente;

namespace ControleDeMedicamentos.ConsoleApp.Compartilhado;

public class ContextoJson
{
    private readonly string caminhoArquivo;
    private readonly JsonSerializerOptions opcoes;

    public List<Fornecedor> Fornecedores { get; set; } = [];
    public List<Paciente> Pacientes { get; set; } = [];
    public List<Medicamento> Medicamentos { get; set; } = [];
    public List<Funcionario> Funcionarios { get; set; } = [];
    public List<Requisicao> Requisicoes { get; set; } = [];

    public ContextoJson()
    {
        string caminhoAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string caminhoPasta = Path.Combine(caminhoAppData, "ControleDeMedicamentos");

        Directory.CreateDirectory(caminhoPasta);
        caminhoArquivo = Path.Combine(caminhoPasta, "dadosSalvos.json");
        opcoes = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            ReferenceHandler = ReferenceHandler.Preserve
        };
    }

    public void Salvar()
    {
        string jsonString = JsonSerializer.Serialize(this, opcoes);
        File.WriteAllText(caminhoArquivo, jsonString);
    }
    public void Carregar()
    {
        if (!File.Exists(caminhoArquivo)) return;

        string jsonString = File.ReadAllText(caminhoArquivo);

        ContextoJson? contexto = JsonSerializer.Deserialize<ContextoJson>(jsonString, opcoes);

        if (contexto is null) return;

        Fornecedores = contexto.Fornecedores;
        Pacientes = contexto.Pacientes;
        Medicamentos = contexto.Medicamentos;
        Funcionarios = contexto.Funcionarios;
        Requisicoes = contexto.Requisicoes;
    }
}
