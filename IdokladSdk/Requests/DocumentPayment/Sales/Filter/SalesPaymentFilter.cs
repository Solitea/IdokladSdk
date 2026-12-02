using System;
using IdokladSdk.Enums;
using IdokladSdk.Models.Payment.DocumentPayments.Sales.List;
using IdokladSdk.Requests.Core.Modifiers.Filters;
using IdokladSdk.Requests.Core.Modifiers.Filters.Common;

namespace IdokladSdk.Requests.DocumentPayment.Sales.Filter
{
    /// <summary>
    /// Filterable properties for <see cref="SalesPaymentFilter"/>.
    /// </summary>
    public class SalesPaymentFilter : IdFilter
    {
        /// <inheritdoc cref="SalesDocumentPaymentListGetModel.PaidDocument"/>
        public FilterItem<int> PartnerId { get; set; } = new FilterItem<int>(nameof(SalesDocumentPaymentListGetModel.PaidDocument.PartnerId));

        /// <inheritdoc cref="SalesDocumentPaymentListGetModel.PaidDocument"/>
        public ContainFilterItem<string> PartnerName { get; set; } = new ContainFilterItem<string>(nameof(SalesDocumentPaymentListGetModel.PaidDocument.PartnerName));

        /// <inheritdoc cref="SalesDocumentPaymentListGetModel"/>
        public FilterItem<int> PaymentOptionId { get; set; } = new FilterItem<int>(nameof(SalesDocumentPaymentListGetModel.PaymentOptionId));

        /// <inheritdoc cref="SalesDocumentPaymentListGetModel"/>
        public CompareFilterItem<DateTime> DateOfPayment { get; set; } = new CompareFilterItem<DateTime>(nameof(SalesDocumentPaymentListGetModel.DateOfPayment));

        /// <inheritdoc cref="SalesDocumentPaymentListGetModel.PaidDocument"/>
        public ContainFilterItem<string> DocumentNumber { get; set; } = new ContainFilterItem<string>(nameof(SalesDocumentPaymentListGetModel.PaidDocument.DocumentNumber));

        /// <inheritdoc cref="SalesDocumentPaymentListGetModel.PaidDocument"/>
        public ContainFilterItem<ApiSalesPaymentForDocumentType> DocumentType { get; set; } = new ContainFilterItem<ApiSalesPaymentForDocumentType>(nameof(SalesDocumentPaymentListGetModel.PaidDocument.DocumentType));

        /// <inheritdoc cref="SalesDocumentPaymentListGetModel.PaidDocument"/>
        public ContainArrayFilterItem DocumentId { get; set; } = new ContainArrayFilterItem("DocumentId");

        /// <inheritdoc cref="SalesDocumentPaymentListGetModel.EetStatus"/>
        public FilterItem<EetStatus> EetStatus { get; set; } = new FilterItem<EetStatus>(nameof(SalesDocumentPaymentListGetModel.EetStatus));

        /// <inheritdoc cref="SalesDocumentPaymentListGetModel.IsEet"/>
        public FilterItem<bool> IsEet { get; set; } = new FilterItem<bool>(nameof(SalesDocumentPaymentListGetModel.IsEet));
    }
}
