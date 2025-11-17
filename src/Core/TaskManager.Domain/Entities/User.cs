using System.ComponentModel.DataAnnotations;
using TaskManager.Domain.Common;

namespace TaskManager.Domain.Entities;

public class User : BaseAuditableEntity
{
    [Required]
    [MaxLength(100)]
    public string Username { get; set; } = null!;

    [Required]
    public string PasswordHash { get; set; } = null!;

    [MaxLength(200)]
    public string? FullName { get; set; }

    public bool IsActive { get; set; } = true;
}