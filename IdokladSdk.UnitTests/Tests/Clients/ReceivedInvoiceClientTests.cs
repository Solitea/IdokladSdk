using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using IdokladSdk.Authentication;
using IdokladSdk.Enums;
using IdokladSdk.Models.ReceivedInvoice;
using IdokladSdk.Serialization;
using IdokladSdk.Validation;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NSubstitute;
using NUnit.Framework;

namespace IdokladSdk.UnitTests.Tests.Clients
{
    public class ReceivedInvoiceClientTests
    {
        [TestCase(ReceivedDocumentType.ReceivedInvoice, 5)]
        [TestCase(ReceivedDocumentType.ReceivedCreditNote, 13)]
        [TestCase(ReceivedDocumentType.ReceivedDebitNote, 14)]
        [TestCase(ReceivedDocumentType.ReceivedTaxDocument, 15)]
        [TestCase(ReceivedDocumentType.ReceivedProformaInvoice, 16)]
        public async Task DefaultAndPost_UseReceivedDocumentType(ReceivedDocumentType documentType, int apiValue)
        {
            using var handler = new RecordingHandler(_ => $"{{\"DocumentType\":{apiValue},\"IsEInvoice\":true,\"EInvoiceChannel\":3}}");
            using var httpClient = new HttpClient(handler);
            var client = CreateApi(httpClient).ReceivedInvoiceClient;

            var defaults = await client.DefaultAsync(documentType);
            var model = new ReceivedInvoicePostModel
            {
                DocumentType = documentType,
                CorrectedDocumentNumber = "original-123",
                CurrencyId = 1,
                DateOfMaturity = new DateTime(2026, 11, 30, 0, 0, 0, DateTimeKind.Utc),
                DateOfReceiving = new DateTime(2026, 11, 18, 0, 0, 0, DateTimeKind.Utc),
                Description = "Received document",
                PartnerId = 1,
                PaymentOptionId = 1,
                Items = new List<ReceivedInvoiceItemPostModel> { new ReceivedInvoiceItemPostModel { Name = "Item", Amount = 1 } }
            };
            var created = await client.PostAsync(model);

            Assert.That(handler.Requests[0].Method, Is.EqualTo(HttpMethod.Get));
            Assert.That(handler.Requests[0].Uri.AbsolutePath, Is.EqualTo("/v3/ReceivedInvoices/Default"));
            Assert.That(handler.Requests[0].Uri.Query, Is.EqualTo($"?documentType={apiValue}"));
            Assert.That(defaults.Data.DocumentType, Is.EqualTo(documentType));
            Assert.That(defaults.Data.IsEInvoice, Is.True);
            Assert.That(defaults.Data.EInvoiceChannel, Is.EqualTo(EInvoiceChannel.XmlSentViaPeppol));
            Assert.That(handler.Requests[1].Method, Is.EqualTo(HttpMethod.Post));
            Assert.That(handler.Requests[1].Uri.AbsolutePath, Is.EqualTo("/v3/ReceivedInvoices"));
            var body = JObject.Parse(handler.Requests[1].Body);
            Assert.That(body["DocumentType"].Value<int>(), Is.EqualTo(apiValue));
            Assert.That(body["CorrectedDocumentNumber"].Value<string>(), Is.EqualTo("original-123"));
            Assert.That(created.Data.DocumentType, Is.EqualTo(documentType));
        }

        [Test]
        public async Task Default_PreservesExistingCallsAndCombinesInboxWithDocumentType()
        {
            using var handler = new RecordingHandler(_ => "{\"DocumentType\":5}");
            using var httpClient = new HttpClient(handler);
            var client = CreateApi(httpClient).ReceivedInvoiceClient;

            await client.DefaultAsync();
            var inboxDefault = await client.DefaultAsync(42);
            await client.DefaultAsync(42, ReceivedDocumentType.ReceivedDebitNote);

            Assert.That(inboxDefault.Data.IsDocumentTypeLocked, Is.Null);
            Assert.That(inboxDefault.Data.EmbeddedAttachments, Is.Null);

            Assert.That(handler.Requests[0].Uri.Query, Is.Empty);
            Assert.That(handler.Requests[1].Uri.Query, Is.EqualTo("?inboxId=42"));
            Assert.That(handler.Requests[2].Uri.Query, Does.Contain("inboxId=42"));
            Assert.That(handler.Requests[2].Uri.Query, Does.Contain("documentType=14"));
            var body = JObject.FromObject(new ReceivedInvoicePostModel());
            Assert.That(body["DocumentType"].Type, Is.EqualTo(JTokenType.Null));
        }

        [Test]
        public async Task PostInboxDefault_PreservesImportFieldsAndOmitsResponseMetadata()
        {
            const string defaults = @"{
                ""InboxId"":42,""DocumentType"":15,""CorrectedDocumentNumber"":""original-123"",
                ""CurrencyId"":1,""DateOfIssue"":""2026-11-18T00:00:00Z"",""DateOfMaturity"":""1753-01-01T00:00:00Z"",
                ""DateOfReceiving"":""2026-11-18T00:00:00Z"",""Description"":""Received tax document"",
                ""PartnerId"":0,""PaymentOptionId"":0,""Iban"":null,""PartnerAddress"":{""Iban"":""SK0000000000000000000000""},
                ""Items"":[{""Name"":""Item"",""Amount"":3.125,""UnitPrice"":33.3333}],
                ""IsEInvoice"":true,""EInvoiceChannel"":3,""IsDocumentTypeLocked"":true,
                ""EmbeddedAttachments"":[{""DocumentReferenceId"":""ref"",""OccurrenceIndex"":1,
                    ""FileName"":""source.pdf"",""MimeCode"":""application/pdf"",""IsReadOnly"":true}]
            }";
            using var handler = new RecordingHandler(request => request.Method == HttpMethod.Get ? defaults : "{\"Id\":43,\"DocumentType\":15}");
            using var httpClient = new HttpClient(handler);
            var client = CreateApi(httpClient).ReceivedInvoiceClient;

            var model = (await client.DefaultAsync(42)).Data;
            Assert.That(model.IsDocumentTypeLocked, Is.True);
            var attachment = model.EmbeddedAttachments.Single();
            Assert.That(attachment.DocumentReferenceId, Is.EqualTo("ref"));
            Assert.That(attachment.OccurrenceIndex, Is.EqualTo(1));
            Assert.That(attachment.FileName, Is.EqualTo("source.pdf"));
            Assert.That(attachment.MimeCode, Is.EqualTo("application/pdf"));
            Assert.That(attachment.IsReadOnly, Is.True);

            var created = await client.PostAsync(model);

            Assert.That(created.Data.Id, Is.EqualTo(43));
            var body = JObject.Parse(handler.Requests[1].Body);
            Assert.That(body["InboxId"].Value<int>(), Is.EqualTo(42));
            Assert.That(body["DocumentType"].Value<int>(), Is.EqualTo(15));
            Assert.That(body["CorrectedDocumentNumber"].Value<string>(), Is.EqualTo("original-123"));
            Assert.That(body["PartnerId"].Value<int>(), Is.Zero);
            Assert.That(body["PaymentOptionId"].Value<int>(), Is.Zero);
            Assert.That(body["DateOfMaturity"].Value<DateTime>().Date, Is.EqualTo(new DateTime(1753, 1, 1)));
            Assert.That(body["Iban"].Type, Is.EqualTo(JTokenType.Null));
            Assert.That(body["Items"][0]["Amount"].Value<decimal>(), Is.EqualTo(3.125m));
            Assert.That(body["Items"][0]["UnitPrice"].Value<decimal>(), Is.EqualTo(33.3333m));
            foreach (var name in new[] { "IsDocumentTypeLocked", "EmbeddedAttachments", "IsEInvoice", "EInvoiceChannel", "VatRegime", "PartnerAddress" })
            {
                Assert.That(body.Property(name), Is.Null, name);
            }
        }

        [TestCase(false, false, false, false)]
        [TestCase(true, false, true, true)]
        [TestCase(false, true, false, true)]
        public void PostValidation_HandlesInboxAndTaxDocumentDefaults(bool fromInbox, bool isTaxDocument, bool acceptsMissingPartner, bool acceptsMissingPayment)
        {
            var model = new ReceivedInvoicePostModel
            {
                InboxId = fromInbox ? 42 : (int?)null,
                DocumentType = isTaxDocument ? ReceivedDocumentType.ReceivedTaxDocument : (ReceivedDocumentType?)null,
                DateOfIssue = new DateTime(2026, 11, 18, 0, 0, 0, DateTimeKind.Utc),
                DateOfMaturity = new DateTime(1753, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            };

            var invalid = new ModelValidator().Validate(model).InvalidProperties;
            Assert.That(model.Validate().InvalidProperties.Keys, Is.EquivalentTo(invalid.Keys));

            Assert.That(invalid.ContainsKey(nameof(model.PartnerId)), Is.EqualTo(!acceptsMissingPartner));
            Assert.That(invalid.ContainsKey(nameof(model.PaymentOptionId)), Is.EqualTo(!acceptsMissingPayment));
            Assert.That(invalid.ContainsKey(nameof(model.DateOfMaturity)), Is.EqualTo(!fromInbox && !isTaxDocument));

            model.DateOfMaturity = model.DateOfMaturity.AddDays(-1);
            model.PartnerId = -1;
            model.PaymentOptionId = -1;

            var invalidWithNegativeValues = model.Validate().InvalidProperties.Keys;
            Assert.That(invalidWithNegativeValues, Does.Contain(nameof(model.DateOfMaturity)));
            Assert.That(invalidWithNegativeValues, Does.Contain(nameof(model.PartnerId)));
            Assert.That(invalidWithNegativeValues, Does.Contain(nameof(model.PaymentOptionId)));
        }

        [Test]
        public async Task ListAndDetail_ReadCorrectionAndElectronicInvoiceMetadata()
        {
            const string document = "{\"Id\":42,\"DocumentType\":13,\"CorrectedDocumentNumber\":\"original-123\",\"IsEInvoice\":true,\"EInvoiceChannel\":3}";
            using var handler = new RecordingHandler(request => request.RequestUri.AbsolutePath.EndsWith("/42", StringComparison.Ordinal)
                ? document : $"{{\"Items\":[{document}],\"TotalItems\":1,\"TotalPages\":1}}");
            using var httpClient = new HttpClient(handler);
            var client = CreateApi(httpClient).ReceivedInvoiceClient;

            var list = await client.List()
                .Filter(filter => filter.DocumentType.IsEqual(ReceivedDocumentType.ReceivedCreditNote))
                .Filter(filter => filter.EInvoiceChannel.IsEqual(EInvoiceChannel.XmlSentViaPeppol))
                .Filter(filter => filter.IsEInvoice.IsEqual(true)).GetAsync();
            var detail = await client.Detail(42).GetAsync();

            var query = Uri.UnescapeDataString(handler.Requests[0].Uri.Query);
            Assert.That(query, Does.Contain("DocumentType~eq~ReceivedCreditNote"));
            Assert.That(query, Does.Contain("IsEInvoice~eq~true"));
            Assert.That(query, Does.Contain("EInvoiceChannel~eq~XmlSentViaPeppol"));
            Assert.That(handler.Requests[1].Uri.AbsolutePath, Is.EqualTo("/v3/ReceivedInvoices/42"));
            foreach (var model in new ReceivedInvoiceListGetModel[] { list.Data.Items.Single(), detail.Data })
            {
                Assert.That(model.DocumentType, Is.EqualTo(ReceivedDocumentType.ReceivedCreditNote));
                Assert.That(model.CorrectedDocumentNumber, Is.EqualTo("original-123"));
                Assert.That(model.IsEInvoice, Is.True);
                Assert.That(model.EInvoiceChannel, Is.EqualTo(EInvoiceChannel.XmlSentViaPeppol));
            }
        }

        [Test]
        public async Task Copy_ReadsPreservedTypeAndResetElectronicInvoiceData()
        {
            using var handler = new RecordingHandler(_ => "{\"DocumentType\":14,\"CorrectedDocumentNumber\":\"\",\"IsEInvoice\":false,\"EInvoiceChannel\":0}");
            using var httpClient = new HttpClient(handler);

            var result = await CreateApi(httpClient).ReceivedInvoiceClient.CopyAsync(42);

            Assert.That(handler.Requests.Single().Uri.AbsolutePath, Is.EqualTo("/v3/ReceivedInvoices/42/Copy"));
            Assert.That(result.Data.DocumentType, Is.EqualTo(ReceivedDocumentType.ReceivedDebitNote));
            Assert.That(result.Data.CorrectedDocumentNumber, Is.Empty);
            Assert.That(result.Data.IsEInvoice, Is.False);
            Assert.That(result.Data.EInvoiceChannel, Is.EqualTo(EInvoiceChannel.None));
        }

        [TestCase(0, true)]
        [TestCase(20, true)]
        [TestCase(21, false)]
        public void CorrectedDocumentNumber_ValidatesLengthAndPatchOmission(int length, bool isValid)
        {
            var patch = new ReceivedInvoicePatchModel { Id = 42 };
            var settings = new PatchRequestJsonSerializerSettings();
            Assert.That(JObject.Parse(JsonConvert.SerializeObject(patch, settings)).Property("CorrectedDocumentNumber"), Is.Null);

            patch.CorrectedDocumentNumber = new string('x', length);

            Assert.That(patch.Validate().IsValid, Is.EqualTo(isValid));
            var body = JObject.Parse(JsonConvert.SerializeObject(patch, settings));
            Assert.That(body["CorrectedDocumentNumber"].Value<string>(), Is.EqualTo(patch.CorrectedDocumentNumber));
        }

        private static DokladApi CreateApi(HttpClient httpClient)
        {
            var authentication = Substitute.For<IAuthentication>();
            var token = new Tokenizer { AccessToken = "test-token", ExpiresIn = 3600, GrantType = GrantType.ClientCredentials };
            authentication.GetTokenAsync(Arg.Any<HttpClient>(), Arg.Any<CancellationToken>()).Returns(Task.FromResult(token));
            return new DokladApi(new ApiContext(new ApiContextConfiguration
            {
                HttpClient = httpClient,
                AppName = "unit-tests",
                AppVersion = "1.0",
                Authentication = authentication,
                Configuration = new DokladConfiguration()
            }));
        }

        private sealed class RecordedRequest
        {
            public HttpMethod Method { get; set; }

            public Uri Uri { get; set; }

            public string Body { get; set; }
        }

        private sealed class RecordingHandler : HttpMessageHandler
        {
            private readonly Func<HttpRequestMessage, string> _data;

            public RecordingHandler(Func<HttpRequestMessage, string> data)
            {
                _data = data;
            }

            public List<RecordedRequest> Requests { get; } = new List<RecordedRequest>();

            protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Requests.Add(new RecordedRequest
                {
                    Method = request.Method,
                    Uri = request.RequestUri,
                    Body = request.Content == null ? null : await request.Content.ReadAsStringAsync()
                });
                return new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent($"{{\"IsSuccess\":true,\"Data\":{_data(request)}}}")
                };
            }
        }
    }
}
