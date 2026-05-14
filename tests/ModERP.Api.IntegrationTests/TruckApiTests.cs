using Xunit;

using System.Net;
using System.Net.Http.Json;
using ModERP.Modules.Trucks.Application.Dtos;
using ModERP.Modules.Trucks.Domain.Enums;
using ModERP.Shared.Pagination;

namespace ModERP.Api.IntegrationTests;

public sealed class TruckApiTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public TruckApiTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Get_trucks_returns_seeded_data()
    {
        var result = await _client.GetFromJsonAsync<PagedResponse<TruckResponse>>("/api/trucks", JsonTestOptions.Default);

        Assert.NotNull(result);
        Assert.True(result!.TotalCount >= 5);
        Assert.Contains(result.Items, x => x.Code == "TRK001");
    }

    [Fact]
    public async Task Create_update_and_delete_truck_work()
    {
        var createResponse = await _client.PostAsJsonAsync("/api/trucks", new CreateTruckRequest("TRK999", "Integration Truck", TruckStatus.Loading, "Created by integration test"), JsonTestOptions.Default);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var created = await createResponse.Content.ReadFromJsonAsync<TruckResponse>(JsonTestOptions.Default);
        Assert.NotNull(created);

        var updateResponse = await _client.PutAsJsonAsync($"/api/trucks/{created!.Id}", new UpdateTruckRequest("TRK999", "Integration Truck Updated", TruckStatus.ToJob, "Updated"), JsonTestOptions.Default);
        Assert.Equal(HttpStatusCode.OK, updateResponse.StatusCode);

        var deleteResponse = await _client.DeleteAsync($"/api/trucks/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }

    [Fact]
    public async Task Invalid_truck_request_returns_problem_details()
    {
        var response = await _client.PostAsJsonAsync("/api/trucks", new CreateTruckRequest("###", "", TruckStatus.Loading, null), JsonTestOptions.Default);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
