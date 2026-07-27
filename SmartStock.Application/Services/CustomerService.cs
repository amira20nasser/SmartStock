using SmartStock.Application.Abstractions.Services;
using SmartStock.Application.DTOs.Customers;
using SmartStock.Application.Exceptions;
using SmartStock.Domain.Entities;
using SmartStock.Domain.Repo;
using SmartStock.Domain.spec;

namespace SmartStock.Application.Services;

public sealed class CustomerService(IUnitOfWork unitOfWork) : ICustomerService
{
    private readonly IGenericRepository<Customer, Guid> _customers = unitOfWork.GetRepository<Customer, Guid>();

    public async Task<CustomerResponse> CreateAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customer = new Customer { Id = Guid.NewGuid() };
        Apply(customer, request);
        await _customers.AddAsync(customer, cancellationToken);
        await unitOfWork.SaveChangesAsync();
        return ToResponse(customer);
    }

    public async Task<CustomerResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        ToResponse(await FindAsync(id, cancellationToken));

    public async Task<IReadOnlyList<CustomerResponse>> ListAsync(string? search, CancellationToken cancellationToken = default)
    {
        var customers = await _customers.ListAsync(new CustomerSearchSpecification(search), cancellationToken);
        return customers.OrderBy(customer => customer.Name).Select(ToResponse).ToList();
    }

    public async Task<CustomerResponse> UpdateAsync(Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await FindAsync(id, cancellationToken);
        Apply(customer, request);
        _customers.Update(customer);
        await unitOfWork.SaveChangesAsync();
        return ToResponse(customer);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await FindAsync(id, cancellationToken);
        _customers.Remove(customer);
        await unitOfWork.SaveChangesAsync();
    }

    private async Task<Customer> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await _customers.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Customer was not found.");

    private static void Apply(Customer customer, CreateCustomerRequest request)
    {
        customer.Name = request.Name.Trim();
        customer.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        customer.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
    }

    private static CustomerResponse ToResponse(Customer customer) => new()
    {
        Id = customer.Id,
        Name = customer.Name,
        Phone = customer.Phone,
        Email = customer.Email
    };
}
