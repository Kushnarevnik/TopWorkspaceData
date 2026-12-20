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

        public async Task<User?> OpenAsync(UserSession session)
        {
            ArgumentNullException.ThrowIfNull(session);

            Console.WriteLine();
            ColorConsole.Write(ConsoleColor.Cyan, "Форма входа:");
            Console.Write("Логин: ");
            Login = (Console.ReadLine() ?? string.Empty).Trim();
            if (Login.Length == 0)
            {
                ColorConsole.WriteLine(ConsoleColor.Red, "Введите логин.");
                return null;
            }

            string password = ReadPassword();
            if (password.Length == 0)
            {
                ColorConsole.WriteLine(ConsoleColor.Red, "Введите пароль.");
                return null;
            }

            try
            {
                return await session.LoginAsync(Login, password);
            }
            catch (ServiceException ex)
            {
                // Показываем отдельное сообщение формы и остаёмся в меню гостя.
                // Сервис различает неверные данные, заблокированную запись и неизвестный статус.
                ColorConsole.WriteLine(ConsoleColor.Red, $"Ошибка входа: {ex.Message}");
                return null;
            }
            finally
            {
                // Форма не сохраняет пароль после проверки.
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
