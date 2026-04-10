using EnterpriseSalesSystem.DataLayer.Context;
using EnterpriseSalesSystem.DataLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.ServiceLayer.Services;

public class CustomerService
{
    private readonly ApplicationDbContext _db;

    public CustomerService()
    {
        _db = new ApplicationDbContext();
    }

    // ── READ ────────────────────────────────────────
    public List<Customer> GetAll()
    {
        return _db.Customers
                  .Include(c => c.SalesRep)
                  .OrderBy(c => c.Name)
                  .ToList();
    }

    public Customer? GetById(int id)
    {
        return _db.Customers
                  .Include(c => c.SalesRep)
                  .Include(c => c.Orders)
                  .Include(c => c.Payments)
                  .FirstOrDefault(c => c.ID == id);
    }

    public List<Customer> GetBySalesRep(int employeeId)
    {
        return _db.Customers
                  .Where(c => c.SalesRepEmployeeNum == employeeId)
                  .OrderBy(c => c.Name)
                  .ToList();
    }

    // ── CREATE ──────────────────────────────────────
    public void Add(Customer customer)
    {
        ValidateCustomer(customer);

        _db.Customers.Add(customer);
        _db.SaveChanges();
    }

    // ── UPDATE ──────────────────────────────────────
    public void Update(Customer customer)
    {
        var existing = _db.Customers.Find(customer.ID)
            ?? throw new InvalidOperationException($"Customer {customer.ID} not found.");

        ValidateCustomer(customer);

        existing.Name = customer.Name;
        existing.FirstName = customer.FirstName;
        existing.LastName = customer.LastName;
        existing.Phone = customer.Phone;
        existing.Address1 = customer.Address1;
        existing.Address2 = customer.Address2;
        existing.City = customer.City;
        existing.State = customer.State;
        existing.PostalCode = customer.PostalCode;
        existing.Country = customer.Country;
        existing.CreditLimit = customer.CreditLimit;
        existing.SalesRepEmployeeNum = customer.SalesRepEmployeeNum;

        _db.SaveChanges();
    }

    // ── DELETE ──────────────────────────────────────
    public void Delete(int id)
    {
        var customer = _db.Customers.Find(id)
            ?? throw new InvalidOperationException($"Customer {id} not found.");

        bool hasOrders = _db.Orders.Any(o => o.CustomerID == id);
        if (hasOrders)
            throw new InvalidOperationException(
                "Cannot delete this customer because they have existing orders.");

        bool hasPayments = _db.Payments.Any(p => p.CustomerID == id);
        if (hasPayments)
            throw new InvalidOperationException(
                "Cannot delete this customer because they have existing payments.");

        _db.Customers.Remove(customer);
        _db.SaveChanges();
    }

    // ── VALIDATION ──────────────────────────────────
    private void ValidateCustomer(Customer customer)
    {
        if (string.IsNullOrWhiteSpace(customer.Name))
            throw new ArgumentException("Customer name is required.");

        if (string.IsNullOrWhiteSpace(customer.Phone))
            throw new ArgumentException("Phone number is required.");

        if (customer.CreditLimit < 0)
            throw new ArgumentException("Credit limit cannot be negative.");
    }
}
