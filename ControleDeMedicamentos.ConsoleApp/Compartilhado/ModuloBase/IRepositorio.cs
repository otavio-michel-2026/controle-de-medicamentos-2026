namespace ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

public interface IRepositorio<T> where T : EntidadeBase<T>
{
    List<T> Registros { get; }
    int Quantidade { get; }
    bool TemRegistros { get; }
    void AdicionarEntidade(T entidade);
    public bool EditarEntidade(Guid id, T entidadeEditada);
    public bool RemoverEntidade(Guid id);
    public T? ObterPorId(Guid id);
    List<T> ObterTodosExceto(List<T>? entidades);
}
