namespace IdokladSdk.Enums
{
    /// <summary>
    /// Result of delivering an invoice generated from a recurring invoice.
    /// </summary>
    public enum RecurringInvoiceDeliveryResult
    {
        /// <summary>
        /// No delivery result is available.
        /// </summary>
        None = 0,

        /// <summary>
        /// The invoice was sent via Peppol.
        /// </summary>
        PeppolSent = 1,

        /// <summary>
        /// Sending the invoice via Peppol failed.
        /// </summary>
        PeppolFailed = -1,

        /// <summary>
        /// The invoice was sent by email.
        /// </summary>
        EmailSent = 2,

        /// <summary>
        /// Sending the invoice by email failed.
        /// </summary>
        EmailFailed = -2,
    }
}
