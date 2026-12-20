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
            Login = (Console.ReadLine() ?? string.Empty).Trim();
            string password = PasswordPrompt.Read("Пароль: ");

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

    }
}
