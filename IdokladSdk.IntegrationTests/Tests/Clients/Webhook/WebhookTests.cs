using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IdokladSdk.Clients;
using IdokladSdk.Enums;
using IdokladSdk.IntegrationTests.Core;
using IdokladSdk.IntegrationTests.Core.Extensions;
using IdokladSdk.Models.Webhook;
using NUnit.Framework;

namespace IdokladSdk.IntegrationTests.Tests.Clients.Webhook
{
    public class WebhookTests : TestBase
    {
        private int _newWebhookId;

        public WebhookClient Client { get; set; }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            InitDokladApi();
            Client = DokladApi.WebhookClient;
        }

        [OneTimeTearDown]
        public async Task OneTimeTearDown()
        {
            if (_newWebhookId > 0)
            {
                await Client.DeleteAsync(_newWebhookId).AssertResult();
            }
        }

        [Test]
        [Order(1)]
        public async Task PostAsync_SuccessfullyPosted()
        {
            // Arrange
            var publicId = new Guid("8747EE0F-652A-4735-9A48-1837EF992BA0");
            var registeredActions = new HashSet<WebhookActionType>();
            var pageNumber = 1;
            var page = await Client.List().Page(pageNumber).GetAsync().AssertResult();
            while (true)
            {
                registeredActions.UnionWith(page.Items
                    .Where(w => w.PublicId == publicId && w.EntityType == WebhookEntityType.Contact)
                    .Select(w => w.ActionType));
                if (pageNumber >= page.TotalPages)
                {
                    break;
                }

                pageNumber++;
                page = await Client.List().Page(pageNumber).GetAsync().AssertResult();
            }

            var availableActions = new[] { WebhookActionType.Insert, WebhookActionType.Update, WebhookActionType.Delete }
                .Where(action => !registeredActions.Contains(action))
                .ToArray();
            Assert.That(availableActions, Is.Not.Empty, "The test webhook needs an unused Contact action.");
            var model = new AgendaWebhookSettingsPostModel
            {
                ActionType = availableActions[0],
                EntityType = WebhookEntityType.Contact,
                PublicId = publicId
            };

            // Act
            var data = await Client.PostAsync(model).AssertResult();
            _newWebhookId = data.Id;

            // Assert
            Assert.That(data.Id, Is.GreaterThan(0));
            Assert.That(data.PublicId, Is.EqualTo(model.PublicId));
            Assert.That(data.ActionType, Is.EqualTo(model.ActionType));
            Assert.That(data.EntityType, Is.EqualTo(model.EntityType));
        }

        [Test]
        [Order(2)]
        public async Task GetDetail_ReturnsWebhook()
        {
            // Act
            var data = await Client.Detail(_newWebhookId).GetAsync().AssertResult();

            // Assert
            Assert.That(data.Id, Is.EqualTo(_newWebhookId));
        }

        [Test]
        [Order(3)]
        public async Task GetList_ReturnsWebhookList()
        {
            // Act
            var data = await Client.List().Filter(w => w.Id.IsEqual(_newWebhookId)).GetAsync().AssertResult();

            // Assert
            Assert.That(data, Is.Not.Null);
            Assert.That(data.Items.Select(w => w.Id), Is.EqualTo(new[] { _newWebhookId }));
        }

        [Test]
        [Order(4)]
        public async Task DeleteAsync_WebhookDeleted()
        {
            // Act
            var data = await Client.DeleteAsync(_newWebhookId).AssertResult();
            _newWebhookId = 0;

            // Assert
            Assert.That(data, Is.True);
        }
    }
}
