namespace ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

public abstract class RepositorioBase<T> : IRepositorio<T> where T : EntidadeBase<T>
{
    protected readonly ContextoJson contexto;
    public List<T> Registros { get; } = [];
    public int Quantidade => Registros.Count;
    public bool TemRegistros => Quantidade != 0;

    public RepositorioBase(ContextoJson contexto)
    {
        this.contexto = contexto;
        Registros = CarregarRegistros();
    }

    protected abstract List<T> CarregarRegistros();

    public void AdicionarEntidade(T entidade)
    {
        entidade.Id = Guid.NewGuid();
        Registros.Add(entidade);
        contexto.Salvar();
    }

    protected bool EditarEntidade(T? entidade, T entidadeEditada)
    {
        if (entidade is null || !Registros.Contains(entidade))
            return false;
        entidade.AtualizarEntidade(entidadeEditada);
        contexto.Salvar();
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
        if (!Registros.Remove(entidade))
            return false;
        contexto.Salvar();
        return true;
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
