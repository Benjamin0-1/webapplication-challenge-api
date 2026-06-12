using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Api.Dtos;
using Api.Services.Interfaces;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Test.Infrastructure;

namespace Test.Controllers;

[Collection("Integration")]
public class ExecutiveControllerTests : IAsyncLifetime
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;
    private string _token = string.Empty;

    public ExecutiveControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client  = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        await _factory.SeedData();
        _token = _factory.GenerateToken();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    private HttpClient AuthorizedClient() =>
        _factory.CreateClient().Also(c =>
            c.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _token));

    private HttpClient MockedClient(Action<IServiceCollection> configure) =>
        _factory.WithWebHostBuilder(b =>
            b.ConfigureTestServices(configure))
        .CreateClient()
        .Also(c =>
            c.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _token));

    // ── Auth guard ────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetClientes_WithoutToken_ReturnsUnauthorized()
    {
        var response = await _client.GetAsync("/api/v1/executive/clientes");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    // ── Real service ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetClientes_WithToken_ReturnsOk()
    {
        var response = await AuthorizedClient()
            .GetAsync("/api/v1/executive/clientes?page=1&pageSize=10");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var body = await response.Content.ReadFromJsonAsync<PaginatedDto<ClientDto>>();
        Assert.NotNull(body);
        Assert.True(body.TotalItems >= 0);
    }

    // ── Mocked IExecutiveService ──────────────────────────────────────────────

    [Fact]
    public async Task GetClientesByEstatus_Active_ReturnsMockedClients()
    {
        var mock = new Mock<IExecutiveService>();
        mock.Setup(s => s.GetClientsByStatusAsync(true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(
            [
                new ClientDto { Id = 1, FirstName = "Ana", LastName = "Martinez",
                                Email = "ana.martinez@test.com", RFC = "MAAA950215AB1",
                                IsActive = true, ExecutiveId = 1, ClientTypeId = 1 }
            ]);

        var response = await MockedClient(s =>
            s.AddScoped<IExecutiveService>(_ => mock.Object))
            .GetAsync("/api/v1/executive/clientes/estatus/true");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var clients = await response.Content.ReadFromJsonAsync<List<ClientDto>>();
        Assert.NotNull(clients);
        Assert.Single(clients);
        mock.Verify(s => s.GetClientsByStatusAsync(true, It.IsAny<CancellationToken>()), Times.Once);
    }
    

    [Fact]
    public async Task UpdateClienteEstatus_ExistingId_ReturnsOk()
    {
        var updated = new ClientDto
        {
            Id = 2, FirstName = "Luis", LastName = "Torres",
            Email = "luis.torres@test.com", RFC = "TOLU880320LT2",
            IsActive = true, ExecutiveId = 1, ClientTypeId = 2
        };

        var mock = new Mock<IExecutiveService>();
        mock.Setup(s => s.UpdateClientStatusAsync(2, true, It.IsAny<CancellationToken>()))
            .ReturnsAsync(updated);

        var response = await MockedClient(s =>
            s.AddScoped<IExecutiveService>(_ => mock.Object))
            .PutAsJsonAsync("/api/v1/executive/clientes/2/estatus", true);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        mock.Verify(s => s.UpdateClientStatusAsync(2, true, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateClienteEstatus_NonExistentId_ReturnsNotFound()
    {
        var mock = new Mock<IExecutiveService>();
        mock.Setup(s => s.UpdateClientStatusAsync(999, It.IsAny<bool>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ClientDto?)null);

        var response = await MockedClient(s =>
            s.AddScoped<IExecutiveService>(_ => mock.Object))
            .PutAsJsonAsync("/api/v1/executive/clientes/999/estatus", true);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        mock.Verify(s => s.UpdateClientStatusAsync(999, true, It.IsAny<CancellationToken>()), Times.Once);
    }
}

file static class HttpClientExtensions
{
    internal static HttpClient Also(this HttpClient client, Action<HttpClient> configure)
    {
        configure(client);
        return client;
    }
}
