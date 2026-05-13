using ControleDeMedicamentos.ConsoleApp.ModuloMedicamento;
using ControleDeMedicamentos.ConsoleApp.ModuloPaciente;

namespace ControleDeMedicamentos.ConsoleApp.ModuloEstoque;

public class RequisicaoSaida : Requisicao
{
    public Paciente Paciente { get; set; } = null!;
    public MedQtd[] Medicamentos { get; set; } = [];

    public RequisicaoSaida() { }

    public RequisicaoSaida(Paciente paciente, MedQtd[] medicamentos) : base()
    {
        Paciente = paciente;
        Medicamentos = medicamentos;
        foreach (MedQtd mq in Medicamentos)
            mq.Medicamento.Quantidade -= mq.Quantidade;
    }
}

public class MedQtd
{
    public Medicamento Medicamento { get; set; } = null!;
    public int Quantidade { get; set; }

    public MedQtd() { }

    public MedQtd(Medicamento medicamento, int quantidade)
    {
        Medicamento = medicamento;
        Quantidade = quantidade;
    }
}
