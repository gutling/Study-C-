namespace Storage.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;

    // Навигационное свойство
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}