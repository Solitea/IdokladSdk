using IdokladSdk.Enums;

namespace IdokladSdk.Models.Payment.DocumentPayments.Sales.Detail
{
    /// <summary>
    /// Base model for sales document payment details.
    /// </summary>
    public abstract class SalesDocumentPaymentBaseGetModel : PaymentBaseGetModel
    {
        /// <summary>
        /// Gets or sets the responsibility for registering the sale in EET.
        /// Only for Czech legislation.
        /// </summary>
        public EetResponsibility EetResponsibility { get; set; }

        /// <summary>
        /// Gets or sets the EET registration status.
        /// Only for Czech legislation.
        /// </summary>
        public EetStatus EetStatus { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the sale is subject to EET.
        /// Only for Czech legislation.
        /// </summary>
        public bool IsEet { get; set; }
    }
}
