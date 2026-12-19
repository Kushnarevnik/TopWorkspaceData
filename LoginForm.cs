namespace TopWorkspace.Data
{
    // Форма входа в консольном интерфейсе: пароль не отображается при вводе.
    public class LoginForm
    {
        public string Login { get; private set; } = string.Empty;

        private LoginForm()
        {
        }

        public static LoginForm CreateEmpty()
        {
            return new LoginForm();
        }

        public async Task<User> OpenAsync(UserSession session)
        {
            ArgumentNullException.ThrowIfNull(session);

            Console.WriteLine();
            ColorConsole.Write(ConsoleColor.Cyan, "Форма входа:");
            Console.Write("Логин: ");
            Login = Console.ReadLine() ?? string.Empty;
            string password = ReadPassword();

            try
            {
                return await session.LoginAsync(Login, password);
            }
            finally
            {
                // Не храним введённый пароль в форме дольше проверки.
                password = string.Empty;
            }
        }

        private static string ReadPassword()
        {
            Console.Write("Пароль: ");

            // Перенаправленный ввод нужен для автоматического запуска из скриптов.
            if (Console.IsInputRedirected)
            {
                return Console.ReadLine() ?? string.Empty;
            }

            System.Text.StringBuilder value = new();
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
                    }
                    continue;
                }

                if (!char.IsControl(key.KeyChar))
                {
                    value.Append(key.KeyChar);
                }
            }
        }
    }
}
