namespace ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

public interface IRepositorio<T> where T : EntidadeBase<T>
{
    List<T> Registros { get; }
    int Quantidade { get; }
    bool TemRegistros { get; }
    void Adicionar(T entidade);
    public bool Editar(Guid id, T entidadeEditada);
    public bool Remover(Guid id);
    public T? ObterPorId(Guid id);
    List<T> ObterTodosExceto(List<T>? entidades);
}
