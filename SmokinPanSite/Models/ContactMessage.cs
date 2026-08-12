namespace SmokinPanSite.Models;

// Một tin nhắn liên hệ đã lưu vào DB (xem docs/BUSINESS_REQUIREMENTS.md).
// Last modified: 2026-08-12
public class ContactMessage
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
