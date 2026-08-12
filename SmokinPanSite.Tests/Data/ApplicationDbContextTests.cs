using Microsoft.EntityFrameworkCore;
using SmokinPanSite.Data;
using SmokinPanSite.Models;
using Xunit;

namespace SmokinPanSite.Tests.Data;

public class ApplicationDbContextTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task SavesAndReadsBackABookingRequest()
    {
        await using var db = CreateContext();

        db.BookingRequests.Add(new BookingRequest
        {
            FullName = "Nguyễn Văn A",
            Phone = "0900000000",
            Email = "a@example.com",
            Branch = Branch.HoangCau,
            ReservationDate = new DateOnly(2026, 8, 20),
            ReservationTime = new TimeOnly(18, 30),
            AdultCount = 2,
            ChildCount = 1,
            CreatedAt = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync();

        var saved = Assert.Single(db.BookingRequests);
        Assert.Equal("Nguyễn Văn A", saved.FullName);
        Assert.Equal(Branch.HoangCau, saved.Branch);
    }

    [Fact]
    public async Task SavesAndReadsBackAContactMessage()
    {
        await using var db = CreateContext();

        db.ContactMessages.Add(new ContactMessage
        {
            FullName = "Trần Thị B",
            Phone = "0911111111",
            Email = "b@example.com",
            Message = "Xin chào, tôi muốn hỏi về đặt bàn nhóm đông.",
            CreatedAt = DateTimeOffset.UtcNow
        });
        await db.SaveChangesAsync();

        var saved = Assert.Single(db.ContactMessages);
        Assert.Equal("Trần Thị B", saved.FullName);
    }
}
