using Api.model;

namespace Api.DTOs.Customer;

public record RequestCreateCustomerDto(
    string Name,
    string Email,
    string Phone,
    string Address
)
{
    public CustomerModel ToCustomerModel()
    {
        return new CustomerModel(this.Name, this.Email, this.Phone, this.Address);
    }
}

