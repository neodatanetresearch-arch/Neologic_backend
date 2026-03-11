using System.ComponentModel.DataAnnotations;

namespace NeologicApi.Models;

public class GlobalSetting
{
    [Key, MaxLength(64)]
    public string Key { get; set; } = string.Empty;
    [MaxLength(512)]
    public string Value { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
