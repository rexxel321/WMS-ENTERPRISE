using System.ComponentModel.DataAnnotations;

namespace WarehouseManagementSystem.Models;

public class Category
{
    public int CategoryId { get; set; }

    [Required, StringLength(80)]
    public string Name { get; set; } = string.Empty;

    [StringLength(240)]
    public string Description { get; set; } = string.Empty;

    public ICollection<Item> Items { get; set; } = new List<Item>();
}
