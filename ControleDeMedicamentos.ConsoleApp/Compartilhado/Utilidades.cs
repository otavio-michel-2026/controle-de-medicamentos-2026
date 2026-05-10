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
                Console.WriteLine(i == indiceSelecionado ? $" > {opcoes[i]}" : $"   {opcoes[i]}");
            Console.WriteLine("⇅ Selecionar | ↲ Confirmar");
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
}
