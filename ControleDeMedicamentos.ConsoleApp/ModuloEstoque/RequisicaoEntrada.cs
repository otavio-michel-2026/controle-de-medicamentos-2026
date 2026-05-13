using ControleDeMedicamentos.ConsoleApp.ModuloFuncionario;
using ControleDeMedicamentos.ConsoleApp.ModuloMedicamento;

namespace ControleDeMedicamentos.ConsoleApp.ModuloEstoque;

public class RequisicaoEntrada : Requisicao
{
    public Medicamento Medicamento { get; set; } = null!;
    public int Quantidade { get; set; }
    public Funcionario Funcionario { get; set; } = null!;

    public RequisicaoEntrada() { }

    public RequisicaoEntrada(Medicamento medicamento, int quantidade, Funcionario funcionario) : base()
    {
        Medicamento = medicamento;
        Funcionario = funcionario;
        Quantidade = quantidade;
        medicamento.Quantidade += Quantidade;
    }
}
