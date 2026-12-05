using System;

namespace BeautySalonSystem.Models
{
    /// <summary>
    /// Представляет отзыв, оставленный клиентом после посещения салона.
    /// </summary>
    public class Review
    {
        /// <summary>
        /// Уникальный идентификатор отзыва.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор записи, к которой относится отзыв.
        /// </summary>
        public int AppointmentId { get; set; }

        /// <summary>
        /// Текст отзыва.
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Оценка от клиента (например, от 1 до 5).
        /// </summary>
        public int Rating { get; set; }

        /// <summary>
        /// Дата и время создания отзыва.
        /// </summary>
        public DateTime CreatedAt { get; set; }
    }
}