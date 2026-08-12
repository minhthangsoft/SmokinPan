using System.ComponentModel.DataAnnotations;

namespace SmokinPanSite.Models;

// Dữ liệu form đăng nhập admin.
// Last modified: 2026-08-12
public class AdminLoginViewModel
{
    [Required(ErrorMessage = "Vui lòng nhập tên đăng nhập")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu")]
    public string Password { get; set; } = string.Empty;
}
