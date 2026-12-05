namespace BeautySalonSystem.Models
{
    /// <summary>
    /// Представляет сотрудника салона (мастера).
    /// </summary>
    public class Master
    {
        /// <summary>
        /// Уникальный идентификатор мастера.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// ФИО мастера.
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Процент от стоимости услуги, который получает мастер.
        /// </summary>
        public int Percent { get; set; }

        /// <summary>
        /// Пароль для входа в личный кабинет мастера.
        /// </summary>
        public string Password { get; set; }
    }
}