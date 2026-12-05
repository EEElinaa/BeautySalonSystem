using System;

namespace BeautySalonSystem.Models
{
    /// <summary>
    /// Представляет информацию об оплате выполненной услуги.
    /// </summary>
    public class Payment
    {
        /// <summary>
        /// Уникальный идентификатор операции оплаты.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Идентификатор записи, по которой была произведена оплата.
        /// </summary>
        public int AppointmentId { get; set; }

        /// <summary>
        /// Общая сумма оплаты.
        /// </summary>
        public decimal TotalAmount { get; set; }

        /// <summary>
        /// Доля мастера от суммы оплаты.
        /// </summary>
        public decimal MasterShare { get; set; }

        /// <summary>
        /// Доля салона (чистая выручка).
        /// </summary>
        public decimal SalonShare { get; set; }

        /// <summary>
        /// Дата и время произведения оплаты.
        /// </summary>
        public DateTime PaymentDate { get; set; }
    }
}