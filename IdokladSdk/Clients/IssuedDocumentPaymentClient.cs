using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IdokladSdk.Clients.Interfaces;
using IdokladSdk.Models.Batch;
using IdokladSdk.Models.Common;
using IdokladSdk.Models.IssuedDocumentPayment;
using IdokladSdk.Requests.Extensions;
using IdokladSdk.Requests.IssuedDocumentPayment;
using IdokladSdk.Response;

namespace IdokladSdk.Clients
{
    /// <summary>
    /// Client for communication with issued document payment endpoints.
    /// </summary>
    public class IssuedDocumentPaymentClient :
        BaseClient,
        IDefaultWithIdRequest<IssuedDocumentPaymentPostModel>,
        IDeleteRequest,
        IFullyUnpayRequest,
        IEntityDetail<IssuedDocumentPaymentDetail>,
        IEntityList<IssuedDocumentPaymentList>,
        IPostRequest<IssuedDocumentPaymentPostModel, IssuedDocumentPaymentGetModel>,
        IPostBatchRequest<IssuedDocumentPaymentPostModel, IssuedDocumentPaymentGetModel>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="IssuedDocumentPaymentClient"/> class.
        /// </summary>
        /// <param name="apiContext">API context.</param>
        public IssuedDocumentPaymentClient(ApiContext apiContext)
            : base(apiContext)
        {
        }

        /// <inheritdoc/>
        public override string ResourceUrl { get; } = "/IssuedDocumentPayments";

        /// <inheritdoc/>
        /// <remarks>The API can include the invoice's EET settings in the default payment model.</remarks>
        public Task<ApiResult<IssuedDocumentPaymentPostModel>> DefaultAsync(int id, CancellationToken cancellationToken = default)
        {
            return DefaultAsync<IssuedDocumentPaymentPostModel>(id, cancellationToken);
        }

        /// <inheritdoc/>
        /// <remarks>A payment registered for EET by iDoklad cannot be deleted.</remarks>
        public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            return DeleteAsync<bool>(id, cancellationToken);
        }

        /// <summary>
        /// Deletes entities.
        /// </summary>
        /// <remarks>A payment registered for EET by iDoklad cannot be deleted.</remarks>
        /// <param name="idBatch">List of entity ids.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns><see cref="ApiBatchResult{TData}"/> instance.</returns>
        public async Task<ApiBatchResult<DeleteResultModel>> DeleteAsync(List<int> idBatch, CancellationToken cancellationToken = default)
        {
            var batch = new BatchModel<int>(idBatch);
            var resource = $"{BatchUrl}";
            var request = await CreateRequestAsync(resource, HttpMethod.Delete, cancellationToken).ConfigureAwait(false);
            request.AddJsonBody(batch);

            return await ExecuteBatchAsync<DeleteResultModel>(request, cancellationToken).ConfigureAwait(false);
        }

        /// <inheritdoc/>
        public IssuedDocumentPaymentDetail Detail(int id)
        {
            return new IssuedDocumentPaymentDetail(id, this);
        }

        /// <inheritdoc/>
        /// <remarks>The API rejects this operation if any payment on the invoice was registered for EET by iDoklad.</remarks>
        public Task<ApiResult<bool>> FullyUnpayAsync(int invoiceId, CancellationToken cancellationToken = default)
        {
            var resourceUrl = $"{ResourceUrl}/FullyUnpay/{invoiceId}";
            return PutAsync<bool>(resourceUrl, null, cancellationToken);
        }

        /// <summary>
        /// Fully pays document.
        /// </summary>
        /// <param name="invoiceId">Id of invoice.</param>
        /// <param name="dateOfPayment">Date of payment.</param>
        /// <param name="salesPosEquipmentId">Sales POS equipment ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns><see cref="ApiResult{TData}"/> instance containing <c>true</c> if full pay was successful, otherwise <c>false</c>.</returns>
        public Task<ApiResult<bool>> FullyPayAsync(int invoiceId, DateTime? dateOfPayment = null, int? salesPosEquipmentId = null, CancellationToken cancellationToken = default)
        {
            return FullyPayCoreAsync(invoiceId, dateOfPayment, salesPosEquipmentId, null, cancellationToken);
        }

        /// <summary>
        /// Fully pays a document with an explicit EET payment setting.
        /// </summary>
        /// <param name="invoiceId">Id of invoice.</param>
        /// <param name="isEet">Whether the payment is for EET.</param>
        /// <param name="dateOfPayment">Date of payment. An EET payment date cannot be in the future.</param>
        /// <param name="salesPosEquipmentId">Sales POS equipment ID. Required when <paramref name="isEet"/> is true.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns><see cref="ApiResult{TData}"/> instance indicating whether full payment succeeded.</returns>
        public Task<ApiResult<bool>> FullyPayAsync(int invoiceId, bool isEet, DateTime? dateOfPayment = null, int? salesPosEquipmentId = null, CancellationToken cancellationToken = default)
        {
            return FullyPayCoreAsync(invoiceId, dateOfPayment, salesPosEquipmentId, isEet, cancellationToken);
        }

        /// <inheritdoc/>
        [Obsolete("Use DocumentPaymentClient.DocumentPaymentClient.Sales methods instead")]
        public IssuedDocumentPaymentList List()
        {
            return new IssuedDocumentPaymentList(this);
        }

        /// <summary>
        /// Returns list of positive payments which have not issued tax document.
        /// </summary>
        /// <returns><see cref="PaymentsForIssuedTaxDocumentGetModel"/> instance containing positive payments without issued tax document.</returns>
        public PaymentsForIssuedTaxDocumentList PaymentsForIssuedTaxDocument()
        {
            return new PaymentsForIssuedTaxDocumentList(this);
        }

        /// <inheritdoc/>
        public Task<ApiResult<IssuedDocumentPaymentGetModel>> PostAsync(IssuedDocumentPaymentPostModel model, CancellationToken cancellationToken = default)
        {
            return PostAsync<IssuedDocumentPaymentPostModel, IssuedDocumentPaymentGetModel>(model, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<ApiBatchResult<IssuedDocumentPaymentGetModel>> PostAsync(List<IssuedDocumentPaymentPostModel> models, CancellationToken cancellationToken = default)
        {
            return PostAsync<IssuedDocumentPaymentPostModel, IssuedDocumentPaymentGetModel>(models, cancellationToken);
        }

        private Task<ApiResult<bool>> FullyPayCoreAsync(int invoiceId, DateTime? dateOfPayment, int? salesPosEquipmentId, bool? isEet, CancellationToken cancellationToken)
        {
            var queryParams = GetQueryParamsForFullyPay(dateOfPayment, salesPosEquipmentId, isEet);
            var resourceUrl = $"{ResourceUrl}/FullyPay/{invoiceId}";
            return PutAsync<bool>(resourceUrl, queryParams, cancellationToken);
        }

        private Dictionary<string, string> GetQueryParamsForFullyPay(DateTime? dateOfPayment, int? salesPosEquipmentId, bool? isEet)
        {
            var queryParams = new Dictionary<string, string>();
            if (isEet.HasValue)
            {
                queryParams.Add("isEet", isEet.Value ? "true" : "false");
            }

            if (dateOfPayment.HasValue)
            {
                queryParams.Add("dateOfPayment", dateOfPayment.Value.ToString(Constants.DateFormat, CultureInfo.InvariantCulture));
            }

            if (salesPosEquipmentId.HasValue)
            {
                queryParams.Add("salesPosEquipmentId", salesPosEquipmentId.Value.ToString(CultureInfo.InvariantCulture));
            }

            return queryParams;
        }
    }
}
