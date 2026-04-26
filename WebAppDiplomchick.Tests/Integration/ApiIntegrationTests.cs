using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using WebAppDiplomchick.Data;

namespace WebAppDiplomchick.Tests.Integration;

public class ApiIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public ApiIntegrationTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_ReturnsToken_ForValidCredentials()
    {
        await EnsureUserAsync("admin_test", "admin123", "Admin");
        var client = _factory.CreateClient();
        var res = await client.PostAsJsonAsync("/api/auth/login", new { login = "admin_test", password = "admin123" });
        res.EnsureSuccessStatusCode();
        var payload = await res.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        Assert.NotNull(payload);
        Assert.True(payload!.ContainsKey("token"));
        Assert.False(string.IsNullOrWhiteSpace(payload["token"]));
    }

    [Fact]
    public async Task GetEquipment_ReturnsUnauthorized_WithoutToken()
    {
        var client = _factory.CreateClient();
        var res = await client.GetAsync("/api/equipment");
        Assert.Equal(HttpStatusCode.Unauthorized, res.StatusCode);
    }

    [Fact]
    public async Task Admin_CanCreateEquipment()
    {
        await EnsureReferenceDataAsync();
        await EnsureUserAsync("admin_case", "admin123", "Admin");
        var client = _factory.CreateClient();
        var token = await LoginAndGetToken(client, "admin_case", "admin123");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var departments = await client.GetFromJsonAsync<List<SimpleLookupDto>>("/api/departments");
        var suppliers = await client.GetFromJsonAsync<List<SimpleSupplierDto>>("/api/suppliers");
        var depId = departments![0].Id;
        var supId = suppliers![0].Id;

        var payload = new
        {
            name = "Test Integration Device",
            serialNumber = "IT-001-TEST",
            purchaseDate = DateTime.UtcNow,
            nextMaintenanceDate = (DateTime?)null,
            departmentId = depId,
            supplierId = supId
        };

        var createRes = await client.PostAsJsonAsync("/api/equipment", payload);
        createRes.EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Created, createRes.StatusCode);
    }

    [Fact]
    public async Task Viewer_CannotCreateEquipment()
    {
        await EnsureReferenceDataAsync();
        await EnsureUserAsync("viewer_case", "viewer123", "Viewer");
        var client = _factory.CreateClient();
        var token = await LoginAndGetToken(client, "viewer_case", "viewer123");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var departments = await client.GetFromJsonAsync<List<SimpleLookupDto>>("/api/departments");
        var suppliers = await client.GetFromJsonAsync<List<SimpleSupplierDto>>("/api/suppliers");
        var depId = departments![0].Id;
        var supId = suppliers![0].Id;

        var payload = new
        {
            name = "Should Be Forbidden",
            serialNumber = "FORBIDDEN-TEST",
            purchaseDate = DateTime.UtcNow,
            nextMaintenanceDate = (DateTime?)null,
            departmentId = depId,
            supplierId = supId
        };

        var createRes = await client.PostAsJsonAsync("/api/equipment", payload);
        Assert.Equal(HttpStatusCode.Forbidden, createRes.StatusCode);
    }

    private static async Task<string> LoginAndGetToken(HttpClient client, string login, string password)
    {
        var loginRes = await client.PostAsJsonAsync("/api/auth/login", new { login, password });
        loginRes.EnsureSuccessStatusCode();
        var loginPayload = await loginRes.Content.ReadFromJsonAsync<Dictionary<string, string>>();
        return loginPayload!["token"];
    }

    private async Task EnsureUserAsync(string login, string password, string role)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var existing = await db.Users.FirstOrDefaultAsync(x => x.Login == login);
        if (existing == null)
        {
            db.Users.Add(new WebAppDiplomchick.Models.User
            {
                Login = login,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role
            });
            await db.SaveChangesAsync();
            return;
        }

        existing.PasswordHash = BCrypt.Net.BCrypt.HashPassword(password);
        existing.Role = role;
        await db.SaveChangesAsync();
    }

    private async Task EnsureReferenceDataAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        if (!await db.Departments.AnyAsync())
            db.Departments.Add(new WebAppDiplomchick.Models.Department { Name = "Test Department" });
        if (!await db.Suppliers.AnyAsync())
            db.Suppliers.Add(new WebAppDiplomchick.Models.Supplier { Name = "Test Supplier", Phone = "000" });
        await db.SaveChangesAsync();
    }
}

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            var dbName = $"WebAppDiplomchickTests_{Guid.NewGuid()}";
            services.RemoveAll(typeof(DbContextOptions<AppDbContext>));
            services.RemoveAll(typeof(AppDbContext));

            var reminderDescriptor = services.SingleOrDefault(
                d => d.ImplementationType != null && d.ImplementationType.Name == "MaintenanceReminderService");
            if (reminderDescriptor != null)
                services.Remove(reminderDescriptor);

            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseInMemoryDatabase(dbName);
            });
        });
    }
}

public class SimpleLookupDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class SimpleSupplierDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}
