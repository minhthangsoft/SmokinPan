using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using SmokinPanSite.Data;
using SmokinPanSite.Models;
using Xunit;

namespace SmokinPanSite.Tests.Controllers;

public class ContactControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public ContactControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetContact_ReturnsRestaurantInfoAndForm()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/lien-he");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("nhahangvian@gmail.com", body);
    }

    [Fact]
    public void MissingMessage_FailsDataAnnotationValidation()
    {
        var model = new ContactFormViewModel
        {
            FullName = "Trần Thị B",
            Phone = "0911111111",
            Email = "b@example.com",
            Message = ""
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(ContactFormViewModel.Message)));
    }

    [Fact]
    public async Task PostSubmit_ValidMessage_SavesToDatabaseAndRedirects()
    {
        using var scopedFactory = new CustomWebApplicationFactory();
        var client = scopedFactory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var form = new Dictionary<string, string>
        {
            ["FullName"] = "Trần Thị B",
            ["Phone"] = "0911111111",
            ["Email"] = "b@example.com",
            ["Message"] = "Nhà hàng có nhận đặt tiệc 20 người không ạ?"
        };

        var response = await client.PostAsync("/lien-he/gui", new FormUrlEncodedContent(form));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        using var scope = scopedFactory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Single(db.ContactMessages);
    }
}
