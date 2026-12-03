using System.ComponentModel.DataAnnotations;

namespace GroceryLists.Models;

public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [RegularExpression(@"\A[^@\s]+@[^@\s]+\.[^@\s]+\z", ErrorMessage = "Email must include a valid domain.")]
    public required string Email { get; set; }
}