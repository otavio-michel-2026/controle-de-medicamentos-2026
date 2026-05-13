using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;
using ControleDeMedicamentos.ConsoleApp.ModuloFornecedor;

namespace ControleDeMedicamentos.ConsoleApp.ModuloMedicamento;

public class Medicamento : EntidadeBase<Medicamento>
{
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public Fornecedor Fornecedor { get; set; } = null!;
    public bool EmFalta => Quantidade < 20;

    public Medicamento() { }
    
    public Medicamento(string nome, string descricao, int quantidade, Fornecedor fornecedor)
    {
        Nome = nome;
        Descricao = descricao;
        Quantidade = quantidade;
        Fornecedor = fornecedor;
    }

    public Medicamento(Medicamento medicamento) : this(medicamento.Nome, medicamento.Descricao, medicamento.Quantidade, medicamento.Fornecedor) { }

    public override void AtualizarEntidade(Medicamento medicamentoEditado)
    {
        if (!Fornecedor.EhIgual(medicamentoEditado.Fornecedor))
        {
            Fornecedor.RemoverMedicamento(this);
            Fornecedor = medicamentoEditado.Fornecedor;
            Fornecedor.AdicionarMedicamento(this);
        }
        Nome = medicamentoEditado.Nome;
        Descricao = medicamentoEditado.Descricao;
        Quantidade = medicamentoEditado.Quantidade;
    }

    public override bool EhIgual(Medicamento medicamento)
    {
        if (medicamento.Nome != Nome
            || medicamento.Descricao != Descricao
            || medicamento.Quantidade != Quantidade
            || medicamento.Fornecedor != Fornecedor)
            return false;
        return true;
    }
}
