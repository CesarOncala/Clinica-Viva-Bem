using System.Net;
using System.Text.Json;

namespace ClinicaVivaBem.Tests.Web;

public sealed class SmokeTests(ClinicaWebApplicationFactory factory) : IClassFixture<ClinicaWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Home_page_returns_200()
    {
        var response = await _client.GetAsync("/", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Clínica Viva Bem", await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("/Doctor")]
    [InlineData("/Patient")]
    [InlineData("/Consultas")]
    public async Task Screens_return_200(string url)
    {
        var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("/Doctor/List")]
    [InlineData("/Patient/List")]
    [InlineData("/Consultas/List")]
    [InlineData("/Consultas/List?Doctor=house&DateStart=2026-01-01&DateEnd=2026-12-31")]
    public async Task List_endpoints_return_DataTables_json(string url)
    {
        var response = await _client.GetAsync(url, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal(JsonValueKind.Array, json.RootElement.GetProperty("aaData").ValueKind);
    }

    [Fact]
    public async Task Scheduling_in_the_past_is_rejected_through_the_endpoint()
    {
        var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["Date"] = "2000-01-01T10:00",
            ["DoctorId"] = "1",
            ["PatientId"] = "1",
        });

        var response = await _client.PostAsync("/Consultas/EditConsulta", form, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.False(json.RootElement.GetProperty("success").GetBoolean());
    }

    [Fact]
    public async Task Deleting_a_missing_appointment_returns_404()
    {
        var response = await _client.DeleteAsync("/Consultas/RemoveConsulta?id=12345", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
