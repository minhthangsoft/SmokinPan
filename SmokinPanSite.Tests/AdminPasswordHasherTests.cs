using Microsoft.AspNetCore.Identity;
using Xunit;

namespace SmokinPanSite.Tests;

public class AdminPasswordHasherTests
{
    [Fact]
    public void HashPassword_ThenVerify_Succeeds()
    {
        var hasher = new PasswordHasher<object>();
        var hash = hasher.HashPassword(new object(), "Correct-Horse-Battery-Staple");

        var result = hasher.VerifyHashedPassword(new object(), hash, "Correct-Horse-Battery-Staple");

        Assert.Equal(PasswordVerificationResult.Success, result);
    }

    [Fact]
    public void HashPassword_ThenVerifyWithWrongPassword_Fails()
    {
        var hasher = new PasswordHasher<object>();
        var hash = hasher.HashPassword(new object(), "Correct-Horse-Battery-Staple");

        var result = hasher.VerifyHashedPassword(new object(), hash, "wrong-password");

        Assert.Equal(PasswordVerificationResult.Failed, result);
    }
}
