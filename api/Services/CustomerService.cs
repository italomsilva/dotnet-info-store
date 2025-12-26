using Api.DTOs.Customer;
using Api.model;
using api.Repository.Interfaces;
using AutoMapper;

namespace api.Services;

public class CustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IMapper _mapper;

    public CustomerService(ICustomerRepository customerRepository, IMapper mapper)
    {
        _customerRepository = customerRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CustomerModel>> GetAllAsync()
    {
        return await _customerRepository.GetAllAsync();
    }

    public async Task<CustomerModel> GetByIdAsync(long id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);
        if (customer == null)
        {
            throw new Exception("Customer not found");
        }
        return customer;
    }

    public async Task<CustomerModel> CreateAsync(RequestCreateCustomerDto dto)
    {
        var customer = dto.ToCustomerModel();
        await _customerRepository.CreateAsync(customer);
        return customer;
    }

    public async Task UpdateAsync(RequestUpdateCustomerDto dto, long id)
    {
        var customer = new CustomerModel(dto.Name, dto.Email, dto.Phone, dto.Address);
        await _customerRepository.UpdateAsync(customer, id);
    }

    public async Task DeleteAsync(long id)
    {
        await _customerRepository.DeleteAsync(id);
    }
}