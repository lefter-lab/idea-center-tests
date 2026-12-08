using System.Net;
using IdeaCenterTests.Config;
using IdeaCenterTests.DTOs;
using RestSharp;
using RestSharp.Authenticators;

namespace IdeaCenterTests.Tests
{
    [TestFixture]
    public class IdeaCenterApiTests
    {
        private const string CreatedMessage = "Successfully created!";
        private const string EditedMessage = "Edited successfully";
        private const string DeletedMessage = "The idea is deleted!";
        private const string NotFoundMessage = "There is no such idea!";

        private static string lastIdeaId = string.Empty;

        private RestClient client = null!;

        [OneTimeSetUp]
        public async Task OneTimeSetUp()
        {
            string token = await GetAccessTokenAsync();

            var options = new RestClientOptions(TestConfig.BaseUrl + "/api/")
            {
                Authenticator = new JwtAuthenticator(token)
            };

            client = new RestClient(options);
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            client?.Dispose();
        }

        [Test, Order(1)]
        public async Task CreateIdea_WithRequiredFields_ReturnsOk()
        {
            var request = new RestRequest("Idea/Create", Method.Post)
                .AddJsonBody(new IdeaDTO
                {
                    Title = "Exam idea",
                    Description = "Idea created by the exam test",
                    Url = string.Empty
                });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Data?.Msg, Is.EqualTo(CreatedMessage));
            });
        }

        [Test, Order(2)]
        public async Task GetAllIdeas_ReturnsNonEmptyArray()
        {
            var request = new RestRequest("Idea/All", Method.Get);

            RestResponse<List<IdeaResponseDTO>> response = await client.ExecuteAsync<List<IdeaResponseDTO>>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Data, Is.Not.Null.And.Not.Empty);
            });

            lastIdeaId = response.Data!.Last().Id;
        }

        [Test, Order(3)]
        public async Task EditLastIdea_ReturnsOk()
        {
            var request = new RestRequest("Idea/Edit", Method.Put)
                .AddQueryParameter("ideaId", lastIdeaId)
                .AddJsonBody(new IdeaDTO
                {
                    Title = "Edited exam idea",
                    Description = "Idea edited by the exam test",
                    Url = string.Empty
                });

            RestResponse<ApiResponseDTO> response = await client.ExecuteAsync<ApiResponseDTO>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Data?.Msg, Is.EqualTo(EditedMessage));
            });
        }

        [Test, Order(4)]
        public async Task DeleteEditedIdea_ReturnsOk()
        {
            var request = new RestRequest("Idea/Delete", Method.Delete)
                .AddQueryParameter("ideaId", lastIdeaId);

            RestResponse<string> response = await client.ExecuteAsync<string>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
                Assert.That(response.Data, Is.EqualTo(DeletedMessage));
            });
        }

        [Test, Order(5)]
        public async Task CreateIdea_WithoutRequiredFields_ReturnsBadRequest()
        {
            var request = new RestRequest("Idea/Create", Method.Post)
                .AddJsonBody(new IdeaDTO
                {
                    Title = string.Empty,
                    Description = string.Empty,
                    Url = string.Empty
                });

            RestResponse response = await client.ExecuteAsync(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test, Order(6)]
        public async Task EditNonExistingIdea_ReturnsBadRequest()
        {
            var request = new RestRequest("Idea/Edit", Method.Put)
                .AddQueryParameter("ideaId", Guid.NewGuid().ToString())
                .AddJsonBody(new IdeaDTO
                {
                    Title = "Missing idea",
                    Description = "Idea that does not exist",
                    Url = string.Empty
                });

            RestResponse<string> response = await client.ExecuteAsync<string>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
                Assert.That(response.Data, Is.EqualTo(NotFoundMessage));
            });
        }

        [Test, Order(7)]
        public async Task DeleteNonExistingIdea_ReturnsBadRequest()
        {
            var request = new RestRequest("Idea/Delete", Method.Delete)
                .AddQueryParameter("ideaId", Guid.NewGuid().ToString());

            RestResponse<string> response = await client.ExecuteAsync<string>(request);

            Assert.Multiple(() =>
            {
                Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
                Assert.That(response.Data, Is.EqualTo(NotFoundMessage));
            });
        }

        private static async Task<string> GetAccessTokenAsync()
        {
            using var anonymousClient = new RestClient(TestConfig.BaseUrl + "/api/");

            var request = new RestRequest("User/Authentication", Method.Post)
                .AddJsonBody(new { email = TestConfig.Email, password = TestConfig.Password });

            RestResponse<LoginResponseDTO> response = await anonymousClient.ExecuteAsync<LoginResponseDTO>(request);

            Assert.That(response.Data?.AccessToken, Is.Not.Null.And.Not.Empty, "Login did not return an access token.");

            return response.Data!.AccessToken;
        }
    }
}
