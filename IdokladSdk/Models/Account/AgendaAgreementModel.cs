using IdokladSdk.Enums;

namespace IdokladSdk.Models.Account
{
    /// <summary>
    /// Agreement recorded for an agenda.
    /// </summary>
    public class AgendaAgreementModel
    {
        /// <summary>
        /// Gets or sets the agreement version.
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// Gets or sets the agreement type.
        /// </summary>
        public AgreementType AgreementType { get; set; }

        /// <summary>
        /// Gets or sets the agreement status.
        /// </summary>
        public AgreementStatus Status { get; set; }
    }
}
