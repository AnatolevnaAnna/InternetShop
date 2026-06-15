using ShopServer.Models;

namespace ShopServer
{
    /// <summary>
    /// Шаблон проектирования Singleton (Одиночка)
    /// Гарантирует, что существует только один экземпляр AppDbContext
    /// </summary>
    public sealed class DatabaseSingleton
    {
        // Статическая переменная для хранения единственного экземпляра
        private static DatabaseSingleton? _instance;

        // Блокировка для потокобезопасности
        private static readonly object _lock = new object();

        // Единственный экземпляр DbContext
        private AppDbContext? _dbContext;

        /// <summary>
        /// Приватный конструктор — запрещаем создание экземпляров извне
        /// </summary>
        private DatabaseSingleton()
        {
            // Инициализация будет при первом обращении
        }

        /// <summary>
        /// Публичное статическое свойство для получения экземпляра
        /// </summary>
        public static DatabaseSingleton Instance
        {
            get
            {
                // Блокировка для потокобезопасности (двойная проверка)
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new DatabaseSingleton();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Получение контекста базы данных
        /// </summary>
        public AppDbContext GetContext()
        {
            if (_dbContext == null)
            {
                _dbContext = new AppDbContext();
            }
            return _dbContext;
        }

        /// <summary>
        /// Освобождение ресурсов (при завершении программы)
        /// </summary>
        public void Dispose()
        {
            _dbContext?.Dispose();
            _dbContext = null;
        }
    }
}