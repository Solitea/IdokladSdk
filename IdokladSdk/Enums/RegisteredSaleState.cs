namespace IdokladSdk.Enums
{
    /// <summary>
    /// RegisteredSaleState.
    /// </summary>
    public enum RegisteredSaleState
    {
        /// <summary>
        /// Unprocessed
        /// </summary>
        New = 0,

        /// <summary>
        /// Registered
        /// </summary>
        Registered = 1,

        /// <summary>
        /// Error
        /// </summary>
        Error = -1,

        /// <summary>
        /// EET registration timed out.
        /// </summary>
        EetTimeoutError = -2,

        /// <summary>
        /// Certificate error.
        /// </summary>
        CertificateError = -3,

        /// <summary>
        /// Validation error.
        /// </summary>
        ValidationError = -4,

        /// <summary>
        /// Unknown error.
        /// </summary>
        UnknownError = -5,
    }
}
