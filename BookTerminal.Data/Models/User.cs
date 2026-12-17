namespace BookTerminal.Data.Models
{
    /// <summary>
    /// Представляет учетную запись сотрудника или авторизованного клиента.
    /// </summary>
    public class User
    {
        /// <summary>
        /// Уникальный идентификатор пользователя.
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Идентификатор роли пользователя.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Фамилия, имя и отчество пользователя.
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Логин для входа в систему.
        /// </summary>
        public string Login { get; set; } = string.Empty;

        /// <summary>
        /// Пароль для входа в систему.
        /// </summary>
        public string Password { get; set; } = string.Empty;

        public Role? Role { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
