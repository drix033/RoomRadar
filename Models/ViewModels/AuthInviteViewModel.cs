using System.ComponentModel.DataAnnotations;

namespace RoomRadar.Models.ViewModels;

public sealed class AuthInviteViewModel
{
    [Required] public string Token { get; set; } = string.Empty;
    [Required] public string Decision { get; set; } = string.Empty;
    [StringLength(100)] public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int Step { get; set; } = 1;
}
