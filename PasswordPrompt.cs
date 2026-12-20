using System.Text;

namespace TopWorkspace.Data
{
    // Общая консольная форма ввода: пароль не показывается на экране.
    internal static class PasswordPrompt
    {
        public static string Read(string prompt)
        {
            Console.Write(prompt);

            // Поддерживаем сценарии, когда ввод перенаправлен из файла или скрипта.
            if (Console.IsInputRedirected)
            {
                return Console.ReadLine() ?? string.Empty;
            }

            StringBuilder value = new();
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(intercept: true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return value.ToString();
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (value.Length > 0)
                    {
                        value.Length--;
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    value.Append(key.KeyChar);
                    Console.Write('*');
                }
            }
        }
    }
}
