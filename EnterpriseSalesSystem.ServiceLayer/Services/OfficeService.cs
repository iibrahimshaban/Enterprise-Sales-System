using EnterpriseSalesSystem.DataLayer.Context;
using EnterpriseSalesSystem.DataLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.ServiceLayer.Services;

public class OfficeService
{
    private readonly ApplicationDbContext _db;

    public OfficeService()
    {
        _db = new ApplicationDbContext();
    }

    // ── READ ────────────────────────────────────────
    public List<Office> GetAll()
    {
        return _db.Offices
                  .OrderBy(o => o.City)
                  .ToList();
    }

    public Office? GetByCode(int code)
    {
        return _db.Offices
                  .Include(o => o.Employees)
                  .FirstOrDefault(o => o.Code == code);
    }

    // ── CREATE ──────────────────────────────────────
    public void Add(Office office)
    {
        if (_db.Offices.Any(o => o.Code == office.Code))
            throw new InvalidOperationException($"Office with code {office.Code} already exists.");

        _db.Offices.Add(office);
        _db.SaveChanges();
    }

    // ── UPDATE ──────────────────────────────────────
    public void Update(Office office)
    {
        var existing = _db.Offices.Find(office.Code)
            ?? throw new InvalidOperationException($"Office {office.Code} not found.");

        existing.City = office.City;
        existing.Phone = office.Phone;
        existing.Address1 = office.Address1;
        existing.Address2 = office.Address2;
        existing.State = office.State;
        existing.Country = office.Country;
        existing.PostalCode = office.PostalCode;
        existing.Territory = office.Territory;

        _db.SaveChanges();
    }

    // ── DELETE ──────────────────────────────────────
    public void Delete(int code)
    {
        var office = _db.Offices.Find(code)
            ?? throw new InvalidOperationException($"Office {code} not found.");

        // Block delete if employees are linked to this office
        bool hasEmployees = _db.Employees.Any(e => e.OfficeCode == code);
        if (hasEmployees)
            throw new InvalidOperationException(
                "Cannot delete this office because it has employees assigned to it. " +
                "Reassign or remove those employees first.");

        _db.Offices.Remove(office);
        _db.SaveChanges();
    }

    // ── HELPERS ─────────────────────────────────────
    public bool CodeExists(int code) =>
        _db.Offices.Any(o => o.Code == code);
}
