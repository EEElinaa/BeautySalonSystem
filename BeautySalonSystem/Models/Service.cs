namespace BeautySalonSystem.Models
{
    /// <summary>
    /// Представляет услугу, оказываемую в салоне.
    /// </summary>
    public class Service
    {
        /// <summary>
        /// Уникальный идентификатор услуги.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название услуги.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Краткое описание услуги.
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Стоимость услуги в рублях.
        /// </summary>
        public decimal Price { get; set; }
    }
}