using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.ModuloMedicamento;

namespace ControleDeMedicamentos.ConsoleApp.ModuloFornecedor;

public class Fornecedor : EntidadeBase<Fornecedor>
{
    public string Nome { get; set; } = string.Empty;
    public string Telefone { get; set; } = string.Empty;
    public string CNPJ { get; set; } = string.Empty;
    public List<Medicamento> medicamentos = [];

    public Fornecedor() { }

    public Fornecedor(string nome, string telefone, string cnpj)
    {
        Nome = nome;
        Telefone = telefone;
        CNPJ = cnpj;
    }

    public Fornecedor(Fornecedor fornecedor) : this(fornecedor.Nome, fornecedor.Telefone, fornecedor.CNPJ) { }

    public void AdicionarMedicamento(Medicamento medicamento)
    {
        medicamentos.Add(medicamento);
    }

    public void RemoverMedicamento(Medicamento medicamento)
    {
        medicamentos.Remove(medicamento);
    }

    public override void AtualizarEntidade(Fornecedor fornecedor)
    {
        Nome = fornecedor.Nome;
        Telefone = fornecedor.Telefone;
        CNPJ = fornecedor.CNPJ;
    }

    public override bool EhIgual(Fornecedor fornecedor)
    {
        if (Nome != fornecedor.Nome || Telefone != fornecedor.Telefone || CNPJ != fornecedor.CNPJ)
            return false;
        return true;
    }
}
