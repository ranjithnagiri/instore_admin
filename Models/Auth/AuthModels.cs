using System.ComponentModel.DataAnnotations;

namespace InStoreAdminPortal.Models.Auth;

public class LoginRequest
{
    [Required, Display(Name = "Mobile / Username")]
    public string Mobile { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}

public class ChangePasswordRequest
{
    [Required, DataType(DataType.Password), Display(Name = "Current Password")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(8), DataType(DataType.Password), Display(Name = "New Password")]
    public string NewPassword { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Display(Name = "Confirm New Password")]
    [Compare(nameof(NewPassword), ErrorMessage = "Passwords do not match.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class RefreshTokenRequest
{
    public string RefreshToken { get; set; } = string.Empty;
}

public class AuthResultResponse
{
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public DateTime AccessTokenExpiresAt { get; set; }
    public bool MustResetPassword { get; set; }
    public long UserId { get; set; }
    public string? UserType { get; set; }
    public List<string>? Roles { get; set; }
    public bool IsNewUser { get; set; }
}

public class CurrentUserResponse
{
    public long UserId { get; set; }
    public string? UserType { get; set; }
    public List<string>? Roles { get; set; }
    public long? CommunityId { get; set; }
    public long? StoreId { get; set; }
    public long? ResidentId { get; set; }
}
