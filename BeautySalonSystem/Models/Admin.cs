namespace BeautySalonSystem.Models
{
    /// <summary>
    /// Представляет администратора системы.
    /// </summary>
    public class Admin
    {
        /// <summary>
        /// Уникальный идентификатор администратора.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Логин администратора.
        /// </summary>
        public string Login { get; set; }

        /// <summary>
        /// Пароль администратора.
        /// </summary>
        public string Password { get; set; }
    }
}