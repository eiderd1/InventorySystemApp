using Xunit;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Inventory.API.Services;
using Inventory.API.Models;
using System.Collections.Generic;

public class AuthServiceTests {
    [Fact]
    public void GenerateJwtToken_Returns_Token() {
        var inMemorySettings = new Dictionary<string,string> { {"Jwt:Key","TestKey0123456789"} };
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();
        var svc = new AuthService(config);
        var u = new User { Id = 1, Username = "admin", Role = "Admin" };
        var token = svc.GenerateJwtToken(u);
        token.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void VerifyPassword_Works() {
        var password = "Secret123!";
        var hash = BCrypt.Net.BCrypt.HashPassword(password);
        var inMemorySettings = new Dictionary<string,string> { {"Jwt:Key","Key"} };
        IConfiguration config = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();
        var svc = new AuthService(config);
        svc.VerifyPassword(password, hash).Should().BeTrue();
    }
}
