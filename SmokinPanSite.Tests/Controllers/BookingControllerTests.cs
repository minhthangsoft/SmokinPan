using System.ComponentModel.DataAnnotations;
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SmokinPanSite.Data;
using SmokinPanSite.Models;
using Xunit;

namespace SmokinPanSite.Tests.Controllers;

public class BookingControllerTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;

    public BookingControllerTests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task GetBooking_ReturnsFormWithLocationOptions()
    {
        var client = _factory.CreateClient();

        var response = await client.GetAsync("/dat-ban");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Hoàng Cầu", body);
        Assert.Contains("Quang Trung", body);
    }

    [Fact]
    public void ValidModel_PassesDataAnnotationValidation()
    {
        var model = new BookingFormViewModel
        {
            FullName = "Nguyễn Văn A",
            Phone = "0900000000",
            Email = "a@example.com",
            Branch = Branch.HoangCau,
            ReservationDate = new DateOnly(2026, 8, 20),
            ReservationTime = new TimeOnly(18, 30),
            AdultCount = 2,
            ChildCount = 0
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.True(isValid, string.Join(", ", results.Select(r => r.ErrorMessage)));
    }

    [Fact]
    public void MissingFullNameAndInvalidEmail_FailsDataAnnotationValidation()
    {
        var model = new BookingFormViewModel
        {
            FullName = "",
            Phone = "0900000000",
            Email = "not-an-email",
            Branch = Branch.HoangCau,
            ReservationDate = new DateOnly(2026, 8, 20),
            ReservationTime = new TimeOnly(18, 30),
            AdultCount = 2,
            ChildCount = 0
        };

        var results = new List<ValidationResult>();
        var isValid = Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(BookingFormViewModel.FullName)));
        Assert.Contains(results, r => r.MemberNames.Contains(nameof(BookingFormViewModel.Email)));
    }

    [Fact]
    public async Task PostSubmit_ValidBooking_SavesToDatabaseAndRedirects()
    {
        using var scopedFactory = new CustomWebApplicationFactory();
        var client = scopedFactory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var form = new Dictionary<string, string>
        {
            ["FullName"] = "Nguyễn Văn A",
            ["Phone"] = "0900000000",
            ["Email"] = "a@example.com",
            ["Branch"] = "HoangCau",
            ["ReservationDate"] = "2026-08-20",
            ["ReservationTime"] = "18:30",
            ["AdultCount"] = "2",
            ["ChildCount"] = "0"
        };

        var response = await client.PostAsync("/dat-ban/dat", new FormUrlEncodedContent(form));

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        using var scope = scopedFactory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Single(db.BookingRequests);
    }
}
