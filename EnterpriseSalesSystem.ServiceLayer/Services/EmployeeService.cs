using EnterpriseSalesSystem.DataLayer.Context;
using EnterpriseSalesSystem.DataLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.ServiceLayer.Services;

public class EmployeeService
{
    private readonly ApplicationDbContext _db;

    public EmployeeService()
    {
        _db = new ApplicationDbContext();
    }

    // ── READ ────────────────────────────────────────
    public List<Employee> GetAll()
    {
        return _db.Employees
                  .Include(e => e.Office)
                  .Include(e => e.Manager)
                  .OrderBy(e => e.LastName)
                  .ToList();
    }

    public Employee? GetById(int id)
    {
        return _db.Employees
                  .Include(e => e.Office)
                  .Include(e => e.Manager)
                  .Include(e => e.Subordinates)
                  .Include(e => e.Customers)
                  .FirstOrDefault(e => e.ID == id);
    }

    // Returns all employees for the ReportsTo ComboBox
    // Excludes the current employee so they can't report to themselves
    public List<Employee> GetAllForComboBox(int? excludeId = null)
    {
        return _db.Employees
                  .Where(e => excludeId == null || e.ID != excludeId)
                  .OrderBy(e => e.LastName)
                  .ToList();
    }

    // ── CREATE ──────────────────────────────────────
    public void Add(Employee employee)
    {
        _db.Employees.Add(employee);
        _db.SaveChanges();
    }

    // ── UPDATE ──────────────────────────────────────
    public void Update(Employee employee)
    {
        var existing = _db.Employees.Find(employee.ID)
            ?? throw new InvalidOperationException($"Employee {employee.ID} not found.");

        // Prevent self-referencing
        if (employee.ReportsTo == employee.ID)
            throw new InvalidOperationException("An employee cannot report to themselves.");

        existing.FirstName = employee.FirstName;
        existing.LastName = employee.LastName;
        existing.Extension = employee.Extension;
        existing.Email = employee.Email;
        existing.JobTitle = employee.JobTitle;
        existing.OfficeCode = employee.OfficeCode;
        existing.ReportsTo = employee.ReportsTo;

        _db.SaveChanges();
    }

    // ── DELETE ──────────────────────────────────────
    public void Delete(int id)
    {
        var employee = _db.Employees.Find(id)
            ?? throw new InvalidOperationException($"Employee {id} not found.");

        // Block if this employee is a sales rep for any customer
        bool isSalesRep = _db.Customers.Any(c => c.SalesRepEmployeeNum == id);
        if (isSalesRep)
            throw new InvalidOperationException(
                "Cannot delete this employee because they are assigned as a sales rep " +
                "for one or more customers. Reassign those customers first.");

        // Block if other employees report to this one
        bool hasSubordinates = _db.Employees.Any(e => e.ReportsTo == id);
        if (hasSubordinates)
            throw new InvalidOperationException(
                "Cannot delete this employee because other employees report to them. " +
                "Reassign those employees first.");

        _db.Employees.Remove(employee);
        _db.SaveChanges();
    }
}

