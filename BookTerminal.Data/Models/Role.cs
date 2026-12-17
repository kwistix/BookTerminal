namespace BookTerminal.Data.Models
{
    /// <summary>
    /// Представляет роль пользователя в системе.
    /// </summary>
    public class Role
    {
        /// <summary>
        /// Уникальный идентификатор роли.
        /// </summary>
        public int RoleId { get; set; }

        /// <summary>
        /// Наименование роли.
        /// </summary>
        public string RoleName { get; set; } = string.Empty;

        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
