using System;

namespace IdokladSdk.Enums
{
    /// <summary>
    /// ReportPaymentOption.
    /// </summary>
    public enum PaymentOption
    {
        /// <summary>
        /// WithoutPayment.
        /// </summary>
        WithoutPayment,

        /// <summary>
        /// WithPayment.
        /// </summary>
        WithPayment,

        /// <summary>
        /// Includes all payments.
        /// </summary>
        [Obsolete("The API includes all payments. Use WithPayment instead.")]
        WithOnlyEetPayment
    }
}
