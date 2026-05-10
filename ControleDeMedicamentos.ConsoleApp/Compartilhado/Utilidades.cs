namespace ControleDeMedicamentos.ConsoleApp.Compartilhado;

public static class Utilidades
{
    public static int SelecionarOpcao(string titulo, string[] opcoes)
    {
        int indiceSelecionado = 0;
        while (true)
        {
            Console.Clear();
            Console.WriteLine(titulo);
            for (int i = 0; i < opcoes.Length; i++)
                Console.WriteLine(i == indiceSelecionado ? $" {">".ColorirString(Cores.Titulo)} {opcoes[i]}" : $"   {opcoes[i]}");
            Console.WriteLine("⇅ Selecionar | ↲ Confirmar".ColorirString(Cores.Titulo));
            ConsoleKey key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    indiceSelecionado = (indiceSelecionado == 0) ? opcoes.Length - 1 : indiceSelecionado - 1;
                    break;

                case ConsoleKey.DownArrow:
                    indiceSelecionado = (indiceSelecionado + 1) % opcoes.Length;
                    break;

                case ConsoleKey.Enter:
                    return indiceSelecionado;
            }
        }
    }
    public static void MensagemEnter(string? mensagem = null)
    {
        Console.WriteLine(mensagem ?? "Pressione ENTER para continuar…");
        while (Console.ReadKey(true).Key != ConsoleKey.Enter) ;
    }

    public static void MensagemErro(string mensagem)
    {
        Console.Clear();
        Console.WriteLine("Erro".ColorirString(Cores.Erro));
        Console.WriteLine(mensagem);
        MensagemEnter();
    }
}
