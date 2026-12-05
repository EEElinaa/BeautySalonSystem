namespace BeautySalonSystem.Models
{
    /// <summary>
    /// Представляет запись клиента на услугу к мастеру.
    /// </summary>
    public class Appointment
    {
        /// <summary>
        /// Уникальный идентификатор записи.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор клиента (null, если запись оформлена гостем).
        /// </summary>
        public int? ClientId { get; set; }

        /// <summary>
        /// Идентификатор мастера, оказывающего услугу.
        /// </summary>
        public int MasterId { get; set; }

        /// <summary>
        /// Идентификатор выбранной услуги.
        /// </summary>
        public int ServiceId { get; set; }

        /// <summary>
        /// Текущий статус записи (Ожидает, Подтверждена, Завершена, Отклонена).
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// Дата и время записи в строковом формате.
        /// </summary>
        public string AppointmentDateTime { get; set; }
    }
}