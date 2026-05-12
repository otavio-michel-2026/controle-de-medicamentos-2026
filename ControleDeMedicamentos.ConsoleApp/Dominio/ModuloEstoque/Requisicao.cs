using System.Text.Json.Serialization;
using ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

namespace ControleDeMedicamentos.ConsoleApp.Dominio.ModuloEstoque;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$tipoRequisicao")]
[JsonDerivedType(typeof(RequisicaoEntrada), "entrada")]
[JsonDerivedType(typeof(RequisicaoSaida), "saida")]
public abstract class Requisicao : EntidadeBase<Requisicao>
{
    public DateTime Data { get; set; }

    public Requisicao()
    {
        Data = DateTime.Now;
    }

    public override void AtualizarEntidade(Requisicao entidade)
    {
        throw new NotImplementedException();
    }

    public override bool EhIgual(Requisicao entidade)
    {
        throw new NotImplementedException();
    }
}
