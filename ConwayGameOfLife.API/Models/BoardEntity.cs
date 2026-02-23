using System.ComponentModel.DataAnnotations;

namespace ConwayGameOfLife.API.Models;

public class BoardEntity
{
    [Key]
    public Guid Id { get; set; }

    // JSON-serialized 2D array of ints (0 = dead, 1 = alive)
    public string StateJson { get; set; } = string.Empty;

    public int Rows { get; set; }
    public int Columns { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
