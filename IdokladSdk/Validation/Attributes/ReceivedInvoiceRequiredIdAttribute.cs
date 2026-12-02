using System.ComponentModel.DataAnnotations;
using IdokladSdk.Enums;
using IdokladSdk.Models.ReceivedInvoice;

namespace IdokladSdk.Validation.Attributes
{
    internal sealed class ReceivedInvoiceRequiredIdAttribute : RequiredNonDefaultAttribute
    {
        public bool AllowZeroForTaxDocument { get; set; }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var model = (ReceivedInvoicePostModel)validationContext.ObjectInstance;
            if (value is int id && id == 0
                && (model.InboxId.HasValue || (AllowZeroForTaxDocument && model.DocumentType == ReceivedDocumentType.ReceivedTaxDocument)))
            {
                return ValidationResult.Success;
            }

            return base.IsValid(value, validationContext);
        }
    }
}
