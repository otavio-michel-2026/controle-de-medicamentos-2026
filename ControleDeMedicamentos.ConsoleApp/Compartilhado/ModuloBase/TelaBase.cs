namespace ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

public abstract class TelaBase<T> where T : EntidadeBase<T>
{
    protected readonly IRepositorio<T> repositorio;
    protected string tituloSingular;
    protected string tituloPlural;

    protected TelaBase(string tituloSingular, string tituloPlural, IRepositorio<T> repositorio)
    {
        this.repositorio = repositorio;
        this.tituloSingular = tituloSingular;
        this.tituloPlural = tituloPlural;
    }

    public abstract void Menu();
    public abstract void Cadastrar();
    public abstract void Editar();
    public abstract void Remover();
    public abstract void Visualizar();
    public abstract T Selecionar(List<T>? entidadesIgnoradas);

}
