using Microsoft.EntityFrameworkCore;

namespace TopWorkspace.Data
{
    // Форма профиля: ФИО, должность/подразделение, контакты и фото.
    // Пустая форма создаётся через CreateEmpty(), затем заполняется из базы или из консоли.
    public class ProfileForm
    {
        public int? UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? Phone { get; set; }
        public int? DepartmentId { get; set; }
        public int? PositionId { get; set; }
        public string? DepartmentName { get; private set; }
        public string? PositionName { get; private set; }

        public byte[]? PhotoData { get; private set; }
        public string? PhotoContentType { get; private set; }
        public bool HasPhoto => PhotoData != null && PhotoData.Length > 0;

        // Пустая форма профиля без данных пользователя
        public static ProfileForm CreateEmpty()
        {
            return new ProfileForm();
        }

        // Заполняет форму текущими данными пользователя и его фото из базы
        public async Task LoadAsync(UserService service, int userId)
        {
            User user = await service.GetUserAsync(userId)
                ?? throw new ServiceException("Пользователь не найден.");
            UserPhoto? photo = await service.GetPhotoAsync(userId);

            UserId = user.UserId;
            FullName = user.FullName;
            Email = user.Email;
            Phone = user.Phone;
            DepartmentId = user.DepartmentId;
            PositionId = user.PositionId;
            DepartmentName = user.Department?.Name;
            PositionName = user.Position?.Name;
            PhotoData = photo?.Data;
            PhotoContentType = photo?.ContentType;
        }

        // Сохраняет форму: данные профиля, подразделение/должность и фото (если оно выбрано)
        public async Task SaveAsync(UserService service, int userId)
        {
            await service.UpdateProfileAsync(userId, FullName, Email, Phone, DepartmentId, PositionId);

            if (HasPhoto)
            {
                await service.SetPhotoAsync(userId, PhotoData!, PhotoContentType ?? "image/png");
            }
        }

        // Показывает заполненную форму профиля в консоли
        public async Task ShowAsync(UserService service, int userId)
        {
            await LoadAsync(service, userId);

            string photoInfo = HasPhoto ? $"{PhotoContentType}, {PhotoData!.Length} байт" : "нет";

            Console.WriteLine();
            ColorConsole.Write(ConsoleColor.Cyan, "Форма профиля:");
            Console.WriteLine($"ФИО: {FullName}");
            Console.WriteLine($"Должность: {PositionName ?? "—"}");
            Console.WriteLine($"Подразделение: {DepartmentName ?? "—"}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Телефон: {Phone ?? "—"}");
            Console.WriteLine($"Фото: {photoInfo}");
        }

        // Открывает форму в консоли для редактирования и сохраняет изменения в базу.
        // Enter оставляет текущее значение, «-» очищает необязательное поле.
        public async Task OpenAsync(AppDbContext context, UserService service, UserSession session)
        {
            await LoadAsync(service, session.UserId!.Value);

            List<Department> departments = await context.Departments.AsNoTracking().OrderBy(d => d.DepartmentId).ToListAsync();
            List<Position> positions = await context.Positions.AsNoTracking().OrderBy(p => p.PositionId).ToListAsync();
            Console.WriteLine($"Подразделения: {string.Join(", ", departments.Select(d => $"{d.DepartmentId} — {d.Name}"))}");
            Console.WriteLine($"Должности: {string.Join(", ", positions.Select(p => $"{p.PositionId} — {p.Name}"))}");

            string fullNameInput = ReadString($"ФИО [{FullName}]: ").Trim();
            if (fullNameInput.Length > 0)
            {
                FullName = fullNameInput;
            }

            string emailInput = ReadString($"Email [{Email}]: ").Trim();
            if (emailInput.Length > 0)
            {
                Email = emailInput;
            }

            string phoneInput = ReadString($"Телефон [{Phone ?? "нет"}] (Enter — оставить, «-» — убрать): ").Trim();
            if (phoneInput == "-")
            {
                Phone = null;
            }
            else if (phoneInput.Length > 0)
            {
                Phone = phoneInput;
            }

            DepartmentId = ReadProfileInt(
                $"ID подразделения [{DepartmentId?.ToString() ?? "нет"}] (Enter — оставить, «-» — убрать): ",
                DepartmentId);
            PositionId = ReadProfileInt(
                $"ID должности [{PositionId?.ToString() ?? "нет"}] (Enter — оставить, «-» — убрать): ",
                PositionId);

            string photoInfo = HasPhoto ? $"{PhotoContentType}, {PhotoData!.Length} байт" : "нет";
            string photoInput = ReadString($"Путь к фото (JPEG/PNG) [{photoInfo}] (Enter — оставить): ").Trim().Trim('"');
            if (photoInput.Length > 0)
            {
                SetPhotoFromFile(photoInput);
            }

            await SaveAsync(service, session.UserId!.Value);
            await session.RefreshAsync();
            ColorConsole.WriteLine(ConsoleColor.Green, "Профиль сохранён.");
        }

        // Читает файл фото и проверяет формат и размер до сохранения
        private void SetPhotoFromFile(string path)
        {
            if (!File.Exists(path))
            {
                ColorConsole.WriteLine(ConsoleColor.Yellow, "Файл не найден, фото не изменено.");
                return;
            }

            string extension = Path.GetExtension(path).ToLowerInvariant();
            string contentType;
            if (extension == ".jpg" || extension == ".jpeg")
            {
                contentType = "image/jpeg";
            }
            else if (extension == ".png")
            {
                contentType = "image/png";
            }
            else
            {
                ColorConsole.WriteLine(ConsoleColor.Yellow, "Допустимые форматы фото: JPEG и PNG.");
                return;
            }

            byte[] data = File.ReadAllBytes(path);
            if (data.Length == 0)
            {
                ColorConsole.WriteLine(ConsoleColor.Yellow, "Файл фото пуст.");
                return;
            }
            if (data.Length > UserService.MaxPhotoBytes)
            {
                ColorConsole.WriteLine(ConsoleColor.Yellow, "Фото больше 2 МБ.");
                return;
            }

            PhotoData = data;
            PhotoContentType = contentType;
        }

        // Чтение строки из консоли; при завершении ввода возвращаем пустую строку
        private static string ReadString(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? string.Empty;
        }

        // Чтение ID для профиля: Enter оставляет старое значение, «-» очищает поле
        private static int? ReadProfileInt(string prompt, int? currentValue)
        {
            while (true)
            {
                string value = ReadString(prompt).Trim();
                if (value.Length == 0)
                {
                    return currentValue;
                }
                if (value == "-")
                {
                    return null;
                }
                if (int.TryParse(value, out int result))
                {
                    return result;
                }
                ColorConsole.WriteLine(ConsoleColor.Yellow, "Введите ID, «-» для очистки или оставьте строку пустой.");
            }
        }
    }
}
