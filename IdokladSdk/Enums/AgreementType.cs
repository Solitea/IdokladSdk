namespace IdokladSdk.Enums
{
    /// <summary>
    /// Type of agenda agreement.
    /// </summary>
    public enum AgreementType : byte
    {
        /// <summary>
        /// Cookies agreement.
        /// </summary>
        GdprCookies = 0,

        /// <summary>
        /// Marketing agreement.
        /// </summary>
        GdprMarketing = 1,

        /// <summary>
        /// AI agreement.
        /// </summary>
        Ai = 2
    }
}
