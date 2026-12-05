namespace BeautySalonSystem.Models
{
    /// <summary>
    /// Представляет клиента салона красоты.
    /// </summary>
    public class Client
    {
        /// <summary>
        /// Уникальный идентификатор клиента.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// ФИО клиента.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Контактный номер телефона.
        /// </summary>
        public string Phone { get; set; }

        /// <summary>
        /// Логин для входа в систему.
        /// </summary>
        public string Login { get; set; }

        /// <summary>
        /// Пароль для входа в систему.
        /// </summary>
        public string Password { get; set; }
    }
}