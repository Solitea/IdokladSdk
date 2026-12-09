using IdokladSdk.Requests.Core.Modifiers.Expand.Common;

namespace IdokladSdk.Requests.Core.Modifiers.Expand.Structure
{
    /// <summary>
    /// Expand options for an item with a VAT code.
    /// </summary>
    public class VatCodeItemExpand : ExpandableEntity
    {
        /// <summary>
        /// Gets or sets the VAT code.
        /// </summary>
        public VatCodeExpand VatCode { get; set; }
    }
}
