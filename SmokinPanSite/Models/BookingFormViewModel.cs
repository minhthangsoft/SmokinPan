using System.ComponentModel.DataAnnotations;

namespace SmokinPanSite.Models;

// Dữ liệu form Đặt bàn — validate rồi map sang BookingRequest khi lưu DB.
// Last modified: 2026-08-12
public class BookingFormViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập họ tên")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
    [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập email")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng chọn cơ sở")]
    public Branch Branch { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn ngày đặt bàn")]
    public DateOnly ReservationDate { get; set; }

    [Required(ErrorMessage = "Vui lòng chọn giờ đặt bàn")]
    public TimeOnly ReservationTime { get; set; }

    [Range(1, 50, ErrorMessage = "Số người lớn phải từ 1 đến 50")]
    public int AdultCount { get; set; } = 1;

    [Range(0, 50, ErrorMessage = "Số trẻ em không hợp lệ")]
    public int ChildCount { get; set; }

    public string? Note { get; set; }
}
