using CarService.DL.Interfaces;
using CarService.DL.LocalDb;
using CarService.Models.Dto;

namespace CarService.DL.Repositories;

internal class CustomerLocalRepository : ICustomerRepository
{
    public void AddCustomer(Customer customer)
    {
        StaticDb.Customers.Add(customer);
    }

    public void DeleteCustomer(Guid id)
    {
        if (id == Guid.Empty) return;
        StaticDb.Customers.RemoveAll(customer => customer.Id == id);
    }

    public List<Customer> GetAllCustomers()
    {
        return StaticDb.Customers;
    }

    public Customer? GetById(Guid id)
    {
        if (id == Guid.Empty) return null;
        return StaticDb.Customers.FirstOrDefault(customer => customer.Id == id);
    }
}
