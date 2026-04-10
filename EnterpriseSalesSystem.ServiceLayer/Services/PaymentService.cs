using EnterpriseSalesSystem.DataLayer.Context;
using EnterpriseSalesSystem.DataLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.ServiceLayer.Services;


public class PaymentService
{
    private readonly ApplicationDbContext _db;

    public PaymentService()
    {
        _db = new ApplicationDbContext();
    }

    // ── READ ────────────────────────────────────────
    public List<Payment> GetAll()
    {
        return _db.Payments
                  .Include(p => p.Customer)
                  .OrderByDescending(p => p.PaymentDate)
                  .ToList();
    }

    public Payment? GetByCheckNum(string checkNum)
    {
        return _db.Payments
                  .Include(p => p.Customer)
                  .FirstOrDefault(p => p.CheckNum == checkNum);
    }

    public List<Payment> GetByCustomer(int customerId)
    {
        return _db.Payments
                  .Where(p => p.CustomerID == customerId)
                  .OrderByDescending(p => p.PaymentDate)
                  .ToList();
    }

    public decimal GetTotalPaidByCustomer(int customerId)
    {
        return _db.Payments
                  .Where(p => p.CustomerID == customerId)
                  .Sum(p => p.Amount);
    }

    // ── CREATE ──────────────────────────────────────
    public void Add(Payment payment)
    {
        if (_db.Payments.Any(p => p.CheckNum == payment.CheckNum))
            throw new InvalidOperationException(
                $"A payment with check number '{payment.CheckNum}' already exists.");

        ValidatePayment(payment);

        _db.Payments.Add(payment);
        _db.SaveChanges();
    }

    // ── UPDATE ──────────────────────────────────────
    public void Update(Payment payment)
    {
        var existing = _db.Payments.Find(payment.CheckNum)
            ?? throw new InvalidOperationException(
                $"Payment with check '{payment.CheckNum}' not found.");

        ValidatePayment(payment);

        existing.CustomerID = payment.CustomerID;
        existing.PaymentDate = payment.PaymentDate;
        existing.Amount = payment.Amount;

        _db.SaveChanges();
    }

    // ── DELETE ──────────────────────────────────────
    public void Delete(string checkNum)
    {
        var payment = _db.Payments.Find(checkNum)
            ?? throw new InvalidOperationException(
                $"Payment with check '{checkNum}' not found.");

        _db.Payments.Remove(payment);
        _db.SaveChanges();
    }

    // ── VALIDATION ──────────────────────────────────
    private void ValidatePayment(Payment payment)
    {
        if (string.IsNullOrWhiteSpace(payment.CheckNum))
            throw new ArgumentException("Check number is required.");

        if (payment.Amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        if (payment.PaymentDate > DateTime.Today)
            throw new ArgumentException("Payment date cannot be in the future.");

        bool customerExists = _db.Customers.Any(c => c.ID == payment.CustomerID);
        if (!customerExists)
            throw new ArgumentException($"Customer {payment.CustomerID} does not exist.");
    }
}
