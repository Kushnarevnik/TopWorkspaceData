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
            string? login = Console.ReadLine();
            if (login == null)
            {
                throw new ServiceException("Ввод завершён.");
            }
            Login = login;
            string password = ReadPassword("Пароль: ");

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

        // Чтение секретной строки: при ручном вводе символы не отображаются
        public static string ReadPassword(string prompt)
        {
            Console.Write(prompt);

            // Перенаправленный ввод нужен для автоматического запуска из скриптов.
            if (Console.IsInputRedirected)
            {
                string? line = Console.ReadLine();
                if (line == null)
                {
                    throw new ServiceException("Ввод завершён.");
                }
                return line;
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
