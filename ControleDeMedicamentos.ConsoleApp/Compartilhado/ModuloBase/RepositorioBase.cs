namespace ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

public abstract class RepositorioBase<T> : IRepositorio<T> where T : EntidadeBase<T>
{
    public List<T> Registros { get; } = [];
    public int Quantidade => Registros.Count;
    public bool TemRegistros => Quantidade != 0;

    public void AdicionarEntidade(T entidade)
    {
        entidade.Id = Guid.NewGuid();
        Registros.Add(entidade);
    }

    protected bool EditarEntidade(T? entidade, T entidadeEditada)
    {
        if (entidade is null || !Registros.Contains(entidade))
            return false;
        entidade.AtualizarEntidade(entidadeEditada);
        return true;
    }

    public bool EditarEntidade(Guid id, T entidadeEditada)
    {
        return EditarEntidade(ObterPorId(id), entidadeEditada);
    }

    protected bool RemoverEntidade(T? entidade)
    {
        if (entidade is null)
            return false;
        return Registros.Remove(entidade);
    }

    public bool RemoverEntidade(Guid id)
    {
        return RemoverEntidade(ObterPorId(id));
    }

    public T? ObterPorId(Guid id)
    {
        return Registros.FirstOrDefault(e => e.Id == id);
    }
    public List<T> ObterTodosExceto(List<T>? entidades)
    {
        entidades ??= [];
        return Registros.Except(entidades).ToList();
    }
}
