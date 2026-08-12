namespace SmokinPanSite.Models;

// Một yêu cầu đặt bàn đã lưu vào DB (xem docs/BUSINESS_REQUIREMENTS.md).
// Last modified: 2026-08-12
public class BookingRequest
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Branch Branch { get; set; }
    public DateOnly ReservationDate { get; set; }
    public TimeOnly ReservationTime { get; set; }
    public int AdultCount { get; set; }
    public int ChildCount { get; set; }
    public string? Note { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
