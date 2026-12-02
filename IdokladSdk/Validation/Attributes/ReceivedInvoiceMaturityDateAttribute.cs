using System.ComponentModel.DataAnnotations;
using IdokladSdk.Enums;
using IdokladSdk.Models.ReceivedInvoice;

namespace IdokladSdk.Validation.Attributes
{
    internal sealed class ReceivedInvoiceMaturityDateAttribute : DateGreaterThanOrEqualThanAnotherDateAttribute
    {
        public ReceivedInvoiceMaturityDateAttribute()
            : base(nameof(ReceivedInvoicePostModel.DateOfIssue))
        {
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var model = (ReceivedInvoicePostModel)validationContext.ObjectInstance;
            if (model.InboxId.HasValue || model.DocumentType == ReceivedDocumentType.ReceivedTaxDocument)
            {
                return ValidationResult.Success;
            }

            return base.IsValid(value, validationContext);
        }
    }
}
