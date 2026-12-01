namespace IdokladSdk.Enums
{
    /// <summary>
    /// RegisteredSaleStatus.
    /// </summary>
    public enum RegisteredSaleStatus
    {
        /// <summary>
        /// Gets or sets new status.
        /// </summary>
        New = 0,

        /// <summary>
        /// Gets or sets registered status.
        /// </summary>
        Registered = 1,

        /// <summary>
        /// Gets or sets EET error status.
        /// </summary>
        EetError = -1,

        /// <summary>
        /// Gets or sets EET timeout error status.
        /// </summary>
        EetTimeoutError = -2,

        /// <summary>
        /// Gets or sets certificate error status.
        /// </summary>
        CertificateError = -3,

        /// <summary>
        /// Gets or sets validation error status.
        /// </summary>
        ValidationError = -4,

        /// <summary>
        /// Gets or sets unknown error status.
        /// </summary>
        UnknownError = -5,
    }
}
