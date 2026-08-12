using Microsoft.EntityFrameworkCore;
using SmokinPanSite.Models;

namespace SmokinPanSite.Data;

// EF Core DbContext cho toàn bộ dữ liệu form (đặt bàn, liên hệ).
// Last modified: 2026-08-12
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<BookingRequest> BookingRequests => Set<BookingRequest>();
    public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
}
