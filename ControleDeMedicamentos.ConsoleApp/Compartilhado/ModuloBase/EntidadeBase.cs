namespace ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

public abstract class EntidadeBase<T> where T : EntidadeBase<T>
{
    public Guid Id { get; set; }

    public abstract void AtualizarEntidade(T entidade);
    public abstract bool VerificarIgualdade(T entidade);
}
