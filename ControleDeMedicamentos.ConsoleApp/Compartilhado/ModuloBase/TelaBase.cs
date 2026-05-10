namespace ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

public abstract class TelaBase<T> : ITela<T> where T : EntidadeBase<T>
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

    public virtual void Menu()
    {
        string titulo = $"Gerenciar {tituloPlural}".ColorirString(Cores.Titulo);
        string[] opcoes = [$"Cadastrar {tituloSingular}", $"Editar {tituloSingular}", $"Remover {tituloSingular}", $"Visualizar {tituloPlural}", "Voltar"];
        while (true)
        {
            switch (Utilidades.SelecionarOpcao(titulo, opcoes))
            {
                case 0:
                    Cadastrar();
                    break;
                case 1:
                    Editar();
                    break;
                case 2:
                    Remover();
                    break;
                case 3:
                    Visualizar();
                    break;
                case 4:
                    return;
            }
        }
    }

    public virtual void Cadastrar()
    {
        Console.WriteLine($"Cadastrar {tituloPlural}".ColorirString(Cores.Titulo));
        T entidade = ObterDadosValidos();

        repositorio.Adicionar(entidade);

        Console.Clear();
        Console.WriteLine($"{entidade.Id}".ColorirString(Cores.Sucesso));
        Console.WriteLine($"Cadastro realizado com sucesso!");
        Console.WriteLine();
        Utilidades.MensagemEnter();
    }
    public virtual void Editar()
    {
        string titulo = $"Editar {tituloSingular}".ColorirString(Cores.Titulo);
        T entidade = Selecionar(titulo);

        bool foiEditado = MenuEditar(titulo, entidade);

        if (foiEditado)
        {
            Console.Clear();
            Console.WriteLine($"{entidade.Id}".ColorirString(Cores.Sucesso));
            Console.WriteLine($"Edição realizada com sucesso!");
            Console.WriteLine();
            Utilidades.MensagemEnter();
        }
    }
    public virtual void Remover()
    {
        string titulo = $"Remover {tituloSingular}".ColorirString(Cores.Titulo);
        T entidade = Selecionar(titulo);

        if (!repositorio.Remover(entidade.Id))
        {
            Utilidades.MensagemErro("Ocorreu um erro na remoção.");
            return;
        }

        Console.Clear();
        Console.WriteLine($"{entidade.Id}".ColorirString(Cores.Sucesso));
        Console.WriteLine($"Remoção realizada com sucesso!");
        Console.WriteLine();
        Utilidades.MensagemEnter();
    }
    public abstract void Visualizar();
    public abstract T Selecionar(string? titulo = null, List<T>? entidadesIgnoradas = null);
    protected abstract T ObterDadosValidos();
    protected abstract bool MenuEditar(string titulo, T entidade);
}
