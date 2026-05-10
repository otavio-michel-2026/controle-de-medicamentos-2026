namespace ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

public interface ITela<T> where T : EntidadeBase<T>
{
    public void Menu();
    public void Cadastrar();
    public void Editar();
    public void Remover();
    protected void Visualizar();
    public T Selecionar(List<T>? entidadesIgnoradas);
}
