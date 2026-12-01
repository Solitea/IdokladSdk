using IdokladSdk.Enums;

namespace IdokladSdk.Models.Notification.NotificationData
{
    /// <summary>
    /// EetUnregisteredSalesMessageModelV2.
    /// </summary>
    public class EetUnregisteredSalesNotificationV2GetModel : NotificationDataGetModel
    {
        /// <summary>
        /// Gets or sets document id.
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Gets or sets document number.
        /// </summary>
        public string DocumentNumber { get; set; }

        /// <summary>
        /// Gets or sets document type.
        /// </summary>
        public DocumentType DocumentType { get; set; }

        /// <summary>
        /// Gets or sets status.
        /// </summary>
        public RegisteredSaleStatus Status { get; set; }
    }
}
