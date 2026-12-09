using IdokladSdk.Enums;

namespace IdokladSdk.Models.RegisteredSale
{
    /// <summary>
    /// Result of retrying or canceling EET registration.
    /// </summary>
    public class RegisterSaleResultGetModel
    {
        /// <summary>
        /// Gets or sets the resulting state of the EET operation.
        /// </summary>
        public RegisteredSaleState State { get; set; }

        /// <summary>
        /// Gets or sets the registered sale details on success.
        /// </summary>
        public RegisteredSaleGetModel RegisteredSale { get; set; }

        /// <summary>
        /// Gets or sets the error message when the EET operation fails.
        /// </summary>
        public string ErrorMessage { get; set; }
    }
}
