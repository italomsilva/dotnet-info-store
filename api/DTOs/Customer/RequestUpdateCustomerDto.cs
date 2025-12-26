namespace Api.DTOs.Customer;

public record RequestUpdateCustomerDto(
    string? Name,
    string? Email,
    string? Phone,
    string? Address
);
