namespace IdokladSdk.Enums
{
    /// <summary>
    /// E-invoice delivery channels supported for recurring invoices.
    /// </summary>
    public enum RecurringEInvoiceChannel
    {
        /// <summary>
        /// No e-invoice delivery channel.
        /// </summary>
        None = 0,

        /// <summary>
        /// Send the e-invoice by email.
        /// </summary>
        XmlSentViaMail = 1,

        /// <summary>
        /// Send the e-invoice through Peppol.
        /// </summary>
        XmlSentViaPeppol = 2,
    }
}
