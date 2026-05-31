namespace Logic.DTOs.Customers;

public class CustomerCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    // RegistrationDate установим автоматически
}