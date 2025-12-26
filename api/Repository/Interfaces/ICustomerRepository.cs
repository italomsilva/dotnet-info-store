using Api.model;

namespace api.Repository.Interfaces;

public interface ICustomerRepository
{
    Task<List<CustomerModel>>  GetAllAsync();
    Task<CustomerModel> GetByIdAsync(long id);
    Task CreateAsync(CustomerModel customer);
    Task UpdateAsync(CustomerModel customer, long id);
    Task DeleteAsync(long id);
}