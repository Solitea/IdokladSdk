using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IdokladSdk.Clients.Interfaces;
using IdokladSdk.Enums;
using IdokladSdk.Exceptions;
using IdokladSdk.Models.ReceivedInvoice;
using IdokladSdk.Requests.Extensions;
using IdokladSdk.Requests.ReceivedInvoice;
using IdokladSdk.Response;
using IdokladSdk.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace IdokladSdk.Clients
{
    /// <summary>
    /// Client for communication with received invoice endpoints.
    /// </summary>
    public class ReceivedInvoiceClient :
        BaseClient,
        ICopyRequest<ReceivedInvoiceDefaultGetModel>,
        IDeleteRequest,
        IEntityList<ReceivedInvoiceList>,
        IEntityDetail<ReceivedInvoiceDetail>,
        IDefaultRequest<ReceivedInvoiceDefaultGetModel>,
        IPostRequest<ReceivedInvoicePostModel, ReceivedInvoiceGetModel>,
        IPatchRequest<ReceivedInvoicePatchModel, ReceivedInvoiceGetModel>,
        IRecountRequest<ReceivedInvoiceRecountPostModel, ReceivedInvoiceRecountGetModel>
    {
        private static readonly CommonJsonSerializerSettings DefaultModelPostSettings = new CommonJsonSerializerSettings
        {
            ContractResolver = new DefaultModelPostContractResolver()
        };

        /// <summary>
        /// Initializes a new instance of the <see cref="ReceivedInvoiceClient"/> class.
        /// </summary>
        /// <param name="apiContext">Context.</param>
        public ReceivedInvoiceClient(ApiContext apiContext)
            : base(apiContext)
        {
        }

        /// <inheritdoc />
        public override string ResourceUrl { get; } = "/ReceivedInvoices";

        /// <inheritdoc />
        public Task<ApiResult<ReceivedInvoiceDefaultGetModel>> CopyAsync(int id, CancellationToken cancellationToken = default)
        {
            var resource = $"{ResourceUrl}/{id}/Copy";
            return GetAsync<ReceivedInvoiceDefaultGetModel>(resource, null, cancellationToken);
        }

        /// <summary>Returns a default model for a received invoice (document type 5).</summary>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The default received invoice model.</returns>
        public Task<ApiResult<ReceivedInvoiceDefaultGetModel>> DefaultAsync(CancellationToken cancellationToken = default)
        {
            return DefaultAsync<ReceivedInvoiceDefaultGetModel>(cancellationToken);
        }

        /// <summary>Returns a default model for the requested received document type.</summary>
        /// <param name="documentType">Received document type.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The default received document model.</returns>
        public Task<ApiResult<ReceivedInvoiceDefaultGetModel>> DefaultAsync(ReceivedDocumentType documentType, CancellationToken cancellationToken = default)
        {
            var queryParams = new Dictionary<string, string>
            {
                { "documentType", ((int)documentType).ToString(CultureInfo.InvariantCulture) }
            };
            return DefaultAsync<ReceivedInvoiceDefaultGetModel>(queryParams, cancellationToken);
        }

        /// <summary>Returns a default model of the requested type based on an inbox record.</summary>
        /// <param name="inboxId">Inbox record ID.</param>
        /// <param name="documentType">Received document type.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns>The default received document model.</returns>
        public Task<ApiResult<ReceivedInvoiceDefaultGetModel>> DefaultAsync(int inboxId, ReceivedDocumentType documentType, CancellationToken cancellationToken = default)
        {
            var queryParams = new Dictionary<string, string>
            {
                { "inboxId", inboxId.ToString(CultureInfo.InvariantCulture) },
                { "documentType", ((int)documentType).ToString(CultureInfo.InvariantCulture) }
            };
            return DefaultAsync<ReceivedInvoiceDefaultGetModel>(queryParams, cancellationToken);
        }

        /// <summary>
        /// Returns a default model with the document type derived from the Inbox item.
        /// For Peppol e-invoices, the API determines the type from the XML.
        /// </summary>
        /// <param name="inboxId">Inbox record ID.</param>
        /// <param name="cancellationToken">Cancellation token.</param>
        /// <returns><see cref="ApiResult{ReceivedInvoiceDefaultGetModel}"/> instance.</returns>
        public Task<ApiResult<ReceivedInvoiceDefaultGetModel>> DefaultAsync(
            int inboxId,
            CancellationToken cancellationToken = default)
        {
            var queryParams = new Dictionary<string, string>() { { "inboxId", inboxId.ToString(CultureInfo.InvariantCulture) } };
            return DefaultAsync<ReceivedInvoiceDefaultGetModel>(queryParams, cancellationToken);
        }

        /// <inheritdoc />
        public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            return DeleteAsync<bool>(id, cancellationToken);
        }

        /// <inheritdoc />
        public ReceivedInvoiceDetail Detail(int id)
        {
            return new ReceivedInvoiceDetail(id, this);
        }

        /// <inheritdoc />
        public ReceivedInvoiceList List()
        {
            return new ReceivedInvoiceList(this);
        }

        /// <inheritdoc />
        public Task<ApiResult<ReceivedInvoiceGetModel>> PostAsync(ReceivedInvoicePostModel model, CancellationToken cancellationToken = default)
        {
            if (model is ReceivedInvoiceDefaultGetModel)
            {
                return PostDefaultModelAsync(model, cancellationToken);
            }

            return PostAsync<ReceivedInvoicePostModel, ReceivedInvoiceGetModel>(model, cancellationToken);
        }

        /// <inheritdoc/>
        public Task<ApiResult<ReceivedInvoiceRecountGetModel>> RecountAsync(ReceivedInvoiceRecountPostModel model, CancellationToken cancellationToken = default)
        {
            var resource = $"{ResourceUrl}/Recount";
            return PostAsync<ReceivedInvoiceRecountPostModel, ReceivedInvoiceRecountGetModel>(resource, model, cancellationToken);
        }

        /// <inheritdoc />
        public Task<ApiResult<ReceivedInvoiceGetModel>> UpdateAsync(ReceivedInvoicePatchModel model, CancellationToken cancellationToken = default)
        {
            return PatchAsync<ReceivedInvoicePatchModel, ReceivedInvoiceGetModel>(model, cancellationToken);
        }

        private async Task<ApiResult<ReceivedInvoiceGetModel>> PostDefaultModelAsync(
            ReceivedInvoicePostModel model, CancellationToken cancellationToken)
        {
            var validationResult = model.Validate();
            if (!validationResult.IsValid)
            {
                throw new IdokladValidationException(validationResult.InvalidProperties);
            }

            var request = await CreateRequestAsync(ResourceUrl, HttpMethod.Post, cancellationToken).ConfigureAwait(false);
            request.AddJsonBody(model, DefaultModelPostSettings);

            return await ExecuteAsync<ReceivedInvoiceGetModel>(request, cancellationToken).ConfigureAwait(false);
        }

        private sealed class DefaultModelPostContractResolver : DefaultContractResolver
        {
            protected override IList<JsonProperty> CreateProperties(Type type, MemberSerialization memberSerialization)
            {
                if (typeof(ReceivedInvoiceDefaultGetModel).IsAssignableFrom(type))
                {
                    type = typeof(ReceivedInvoicePostModel);
                }

                return base.CreateProperties(type, memberSerialization);
            }
        }
    }
}
