// --------------------------------------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: 2026 Siemens AG
//
//  SPDX-License-Identifier: MIT
// -------------------------------------------------------------------------------------------------------------------- 

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SIT.APICommunications.Model;
using SIT.Common.Model;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;

namespace SIT.APICommunications.UTest
{
    [TestFixture]
    public class SW360ApicommunicationUTest
    {
        readonly SW360ConnectionSettings connectionSettings = new SW360ConnectionSettings();

        private sealed class SequenceHttpMessageHandler : HttpMessageHandler
        {
            private readonly Queue<HttpResponseMessage> responses;
            private readonly bool requirePagination;

            public SequenceHttpMessageHandler(bool requirePagination, params HttpResponseMessage[] responses)
            {
                this.requirePagination = requirePagination;
                this.responses = new Queue<HttpResponseMessage>(responses);
            }

            protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            {
                Assert.That(request.RequestUri, Is.Not.Null);
                if (requirePagination)
                {
                    Assert.That(request.RequestUri!.AbsoluteUri, Does.Contain("page="));
                    Assert.That(request.RequestUri.AbsoluteUri, Does.Contain("page_entries=100"));
                }
                return Task.FromResult(responses.Dequeue());
            }
        }

        [Test]
        public void Constructors_PreserveOriginalOverloads()
        {
            Assert.DoesNotThrow(() => new SW360Apicommunication(connectionSettings));
            Assert.DoesNotThrow(() => new SW360Apicommunication(connectionSettings, null));
            Assert.DoesNotThrow(() => new SW360Apicommunication(connectionSettings, null, new HttpClient()));
        }

        [SetUp]
        public void Setup()
        {
            connectionSettings.Timeout = 5;
            connectionSettings.SW360AuthTokenType = "Token";
            connectionSettings.SW360URL = "";
        }

        [Test]
        public async Task GetReleases_MergesAllPages()
        {
            connectionSettings.SW360URL = "https://sw360.example";
            HttpMessageHandler handler = new SequenceHttpMessageHandler(true,
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"_embedded\":{\"sw360:releases\":[{\"id\":\"release-1\"}]},\"page\":{\"totalPages\":2}}", Encoding.UTF8, "application/json")
                },
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"_embedded\":{\"sw360:releases\":[{\"id\":\"release-2\"}]},\"page\":{\"totalPages\":2}}", Encoding.UTF8, "application/json")
                });

            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings, null, new HttpClient(handler));
            string result = await communication.GetReleases();
            JObject json = JObject.Parse(result);

            Assert.That(json.SelectToken("_embedded['sw360:releases'][0].id")?.Value<string>(), Is.EqualTo("release-1"));
            Assert.That(json.SelectToken("_embedded['sw360:releases'][1].id")?.Value<string>(), Is.EqualTo("release-2"));
        }

        [Test]
        public async Task GetComponents_MergesAllPages()
        {
            connectionSettings.SW360URL = "https://sw360.example";
            HttpMessageHandler handler = new SequenceHttpMessageHandler(true,
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"_embedded\":{\"sw360:components\":[{\"id\":\"component-1\"}]},\"page\":{\"totalPages\":2}}", Encoding.UTF8, "application/json")
                },
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"_embedded\":{\"sw360:components\":[{\"id\":\"component-2\"}]},\"page\":{\"totalPages\":2}}", Encoding.UTF8, "application/json")
                });

            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings, null, new HttpClient(handler));
            string result = await communication.GetComponents();
            JObject json = JObject.Parse(result);

            Assert.That(json.SelectToken("_embedded['sw360:components'][0].id")?.Value<string>(), Is.EqualTo("component-1"));
            Assert.That(json.SelectToken("_embedded['sw360:components'][1].id")?.Value<string>(), Is.EqualTo("component-2"));
        }
        [Test]
        public async Task GetReleases_NoContentReturnsEmptyCollection()
        {
            connectionSettings.SW360URL = "https://sw360.example";
            HttpMessageHandler handler = new SequenceHttpMessageHandler(true,
                new HttpResponseMessage(HttpStatusCode.NoContent));

            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings, null, new HttpClient(handler));
            string result = await communication.GetReleases();
            JObject json = JObject.Parse(result);

            Assert.That(json.SelectToken("_embedded['sw360:releases']")?.Count(), Is.EqualTo(0));
        }

        [Test]
        public async Task GetReleases_MissingPageMetadataStopsAfterFirstPage()
        {
            connectionSettings.SW360URL = "https://sw360.example";
            HttpMessageHandler handler = new SequenceHttpMessageHandler(true,
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"_embedded\":{\"sw360:releases\":[{\"id\":\"release-1\"}]}}", Encoding.UTF8, "application/json")
                });

            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings, null, new HttpClient(handler));
            string result = await communication.GetReleases();
            JObject json = JObject.Parse(result);

            Assert.That(json.SelectToken("_embedded['sw360:releases'][0].id")?.Value<string>(), Is.EqualTo("release-1"));
            Assert.That(json.SelectToken("page.totalPages")?.Value<int>(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetReleases_MalformedPageMetadataStopsAfterFirstPage()
        {
            connectionSettings.SW360URL = "https://sw360.example";
            HttpMessageHandler handler = new SequenceHttpMessageHandler(true,
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{\"_embedded\":{\"sw360:releases\":[{\"id\":\"release-1\"}]},\"page\":{\"totalPages\":\"bad\"}}", Encoding.UTF8, "application/json")
                });

            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings, null, new HttpClient(handler));
            string result = await communication.GetReleases();
            JObject json = JObject.Parse(result);

            Assert.That(json.SelectToken("_embedded['sw360:releases'][0].id")?.Value<string>(), Is.EqualTo("release-1"));
            Assert.That(json.SelectToken("page.totalPages")?.Value<int>(), Is.EqualTo(1));
        }

        [Test]
        public void GetComponents_HttpFailureThrows()
        {
            connectionSettings.SW360URL = "https://sw360.example";
            HttpMessageHandler handler = new SequenceHttpMessageHandler(true,
                new HttpResponseMessage(HttpStatusCode.InternalServerError));

            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings, null, new HttpClient(handler));

            Assert.ThrowsAsync<HttpRequestException>(async () => await communication.GetComponents());
        }

        [Test]
        public void GetComponents_MalformedJsonThrowsInvalidOperationException()
        {
            connectionSettings.SW360URL = "https://sw360.example";
            HttpMessageHandler handler = new SequenceHttpMessageHandler(true,
                new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent("{malformed", Encoding.UTF8, "application/json")
                });

            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings, null, new HttpClient(handler));

            Assert.ThrowsAsync<InvalidOperationException>(async () => await communication.GetComponents());
        }

        [Test]
        public void GetReleases_PageCapThrowsForIncompleteResult()
        {
            connectionSettings.SW360URL = "https://sw360.example";
            HttpResponseMessage[] responses = new HttpResponseMessage[100];
            for (int index = 0; index < 100; index++)
            {
                responses[index] = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent($"{{\"_embedded\":{{\"sw360:releases\":[{{\"id\":\"release-{index}\"}}]}},\"page\":{{\"totalPages\":101}}}}", Encoding.UTF8, "application/json")
                };
            }

            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings, null, new HttpClient(new SequenceHttpMessageHandler(true, responses)));

            Assert.ThrowsAsync<InvalidOperationException>(async () => await communication.GetReleases());
        }

        [Test]
        public void SW360Apicommunication_TriggerFossologyProcess_ReturnsInvalidOperationException()
        {
            // Arrange
            var releaseId = "12345";
            var sw360link = "someLink";

            // Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.TriggerFossologyProcess(releaseId, sw360link));
        }
        [Test]
        public void SW360Apicommunication_GetComponentByExternalId_ReturnsInvalidOperationException()
        {
            // Arrange
            var purlId = "12345";
            var externalIdKey = "someLink";

            // Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetComponentByExternalId(purlId, externalIdKey));
        }
        [Test]
        public void SW360Apicommunication_UpdateLinkedRelease_ReturnsInvalidOperationException()
        {
            // Arrange
            var projectId = "12345";
            var releaseId = "someLink";
            UpdateLinkedRelease updateLinkedRelease = new UpdateLinkedRelease();
            // Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.UpdateLinkedRelease(projectId, releaseId, updateLinkedRelease));
        }
        [Test]
        public void SW360Apicommunication_CreateComponent_PropagatesHttpFailure()
        {
            connectionSettings.SW360URL = "https://sw360.example";
            CreateComponent createComponentContent = new CreateComponent();
            HttpMessageHandler handler = new SequenceHttpMessageHandler(false,
                new HttpResponseMessage(HttpStatusCode.BadGateway));
            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings, null, new HttpClient(handler));

            Assert.ThrowsAsync<HttpRequestException>(async () => await communication.CreateComponent(createComponentContent));
        }
        [Test]
        public void SW360Apicommunication_CreateRelease_ReturnsInvalidOperationException()
        {
            // Arrange
            Releases createReleaseContent = new Releases();

            // Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.CreateRelease(createReleaseContent));
        }
        [Test]
        public void SW360Apicommunication_UpdateRelease_ReturnsInvalidOperationException()
        {
            // Arrange
            var releaseId = "12345";
            var jsonString = JsonConvert.SerializeObject(new { });
            var httpContent = new StringContent(jsonString, Encoding.UTF8, "application/json");

            // Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.UpdateRelease(releaseId, httpContent));
        }

        [Test]
        public void SW360Apicommunication_DownloadAttachmentUsingWebClient_ThrowsWebException()
        {
            // Arrange
            var attachmentDownloadLink = "https://example.com/attachment";
            var fileName = "test-file";

            // Act & Assert
            Assert.Throws<WebException>(() =>
                new SW360Apicommunication(connectionSettings).DownloadAttachmentUsingWebClient(attachmentDownloadLink, fileName));
        }
        [Test]
        public void SW360Apicommunication_GetAllReleasesWithAllData_ThrowsInvalidOperationException()
        {
            // Arrange
            var page = 1;
            var pageEntries = 10;

            // Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            // Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetAllReleasesWithAllData(page, pageEntries));
        }

        [Test]
        public void SW360Apicommunication_AttachComponentSourceToSW360_InvalidReleaseIdProducesControlledFailure()
        {
            AttachReport attachReport = new AttachReport
            {
                ReleaseId = "http://[invalid",
                AttachmentFile = "test-file"
            };
            SW360Apicommunication communication = new SW360Apicommunication(connectionSettings);

            Assert.Throws<UriFormatException>(() => communication.AttachComponentSourceToSW360(attachReport, new ComparisonBomData()));
        }

        [Test]
        public void SW360Apicommunication_GetProjects_ReturnsInvalidOperationException()
        {
            //Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetProjects());
        }

        [Test]
        public void SW360Apicommunication_GetSw360Users_ReturnsInvalidOperationException()
        {
            //Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetSw360Users());
        }

        [Test]
        public void SW360Apicommunication_GetProjectsByName_ReturnsInvalidOperationException()
        {
            //Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetProjectsByName(""));
        }

        [Test]
        public void SW360Apicommunication_GetProjectsByTag_ReturnsInvalidOperationException()
        {
            //Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetProjectsByTag(""));
        }

        [Test]
        public void SW360Apicommunication_CheckFossologyProcessStatus_ReturnsInvalidOperationException()
        {
            //Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.CheckFossologyProcessStatus(""));
        }

        [Test]
        public void SW360Apicommunication_GetReleaseByLink_ReturnsInvalidOperationException()
        {
            //Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetReleaseByLink(""));
        }

        [Test]
        public void SW360Apicommunication_GetComponentUsingName_ReturnsInvalidOperationException()
        {
            //Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetComponentUsingName(""));
        }

        [Test]
        public void SW360Apicommunication_GetReleaseAttachments_ReturnsInvalidOperationException()
        {
            //Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetReleaseAttachments(""));
        }

        [Test]
        public void SW360Apicommunication_GetAttachmentInfo_ReturnsInvalidOperationException()
        {
            //Arrange & Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetAttachmentInfo(""));
        }

        [Test]
        public void SW360Apicommunication_DownloadAttachmentUsingWebClient_ReturnsUriFormatException()
        {
            //Arrange & Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<UriFormatException>(() => { sW360Apicommunication.DownloadAttachmentUsingWebClient("attachmentDownloadLink", ""); return Task.CompletedTask; });
        }

        [Test]
        public void SW360Apicommunication_GetReleaseByCompoenentName_ReturnsInvalidOperationException()
        {
            //Arrange & Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetReleaseByCompoenentName(""));
        }

        [Test]
        public void SW360Apicommunication_GetComponentDetailsByUrl_ReturnsInvalidOperationException()
        {
            //Arrange & Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetComponentDetailsByUrl(""));
        }
        [Test]
        public void SW360Apicommunication_GetComponentByName_ReturnsInvalidOperationException()
        {
            //Arrange & Act
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.GetComponentByName(""));
        }
        [Test]
        public void SW360Apicommunication_UpdateComponent_ReturnsInvalidOperationException()
        {
            //Arrange
            HttpContent httpContent;
            var jsonString = JsonConvert.SerializeObject("");
            httpContent = new StringContent(jsonString, Encoding.UTF8, "application/json");

            //Arrange
            SW360Apicommunication sW360Apicommunication = new SW360Apicommunication(connectionSettings);

            //Assert
            Assert.ThrowsAsync<InvalidOperationException>(async () => await sW360Apicommunication.UpdateComponent("", httpContent));
        }
    }
}