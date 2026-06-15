using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;

namespace GroceriesFinder.Domain;

public class GroceryStore
{
    [Key] 
    public int Id { get; set; }
    [Required]
    public required string Name { get; set; }
    [Required]
    public required string City { get; set; }
    [Required]
    public required string Address { get; set; }
}