namespace SmokinPanSite.Options;

// Cấu hình tài khoản admin duy nhất — Username + PasswordHash lấy từ user-secrets, không commit plaintext.
// Last modified: 2026-08-12
public class AdminCredentialsOptions
{
    public const string SectionName = "AdminCredentials";

    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
}
