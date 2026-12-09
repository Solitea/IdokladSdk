namespace IdokladSdk.Enums
{
    /// <summary>
    /// EET mode for a payment option.
    /// </summary>
    public enum EetMode
    {
        /// <summary>
        /// Never register sales.
        /// </summary>
        Never = 0,

        /// <summary>
        /// Do not register sales by default.
        /// </summary>
        RatherNot = 1,

        /// <summary>
        /// Register sales by default.
        /// </summary>
        RatherYes = 2,

        /// <summary>
        /// Always register sales.
        /// </summary>
        Always = 3
    }
}
