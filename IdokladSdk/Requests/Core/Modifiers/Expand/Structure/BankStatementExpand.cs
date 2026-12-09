using IdokladSdk.Requests.Core.Modifiers.Expand.Common;

namespace IdokladSdk.Requests.Core.Modifiers.Expand.Structure
{
    /// <summary>
    /// BankStatementExpand.
    /// </summary>
    public class BankStatementExpand : ExpandableEntity
    {
        /// <summary>
        /// Gets or sets numeric sequence.
        /// </summary>
        public NumericSequenceExpand NumericSequence { get; set; }

        /// <summary>
        /// Gets or sets bank account.
        /// </summary>
        public BankAccountExpand BankAccount { get; set; }

        /// <summary>
        /// Gets or sets the constant symbol.
        /// </summary>
        public ConstantSymbolExpand ConstantSymbol { get; set; }

        /// <summary>
        /// Gets or sets the currency.
        /// </summary>
        public CurrencyExpand Currency { get; set; }

        /// <summary>
        /// Gets or sets the statement items.
        /// </summary>
        public VatCodeItemExpand Items { get; set; }

        /// <summary>
        /// Gets or sets partner.
        /// </summary>
        public ContactExpand Partner { get; set; }

        /// <summary>
        /// Gets or sets tags.
        /// </summary>
        public TagsExpand Tags { get; set; }
    }
}
