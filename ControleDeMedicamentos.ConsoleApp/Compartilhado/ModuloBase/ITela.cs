namespace ControleDeMedicamentos.ConsoleApp.Compartilhado.ModuloBase;

public interface ITela<T> where T : EntidadeBase<T>
{
    void Menu();
    void Cadastrar();
    void Editar();
    void Remover();
    void Visualizar();
    T Selecionar(string? titulo = null, List<T>? entidadesIgnoradas = null);
}
