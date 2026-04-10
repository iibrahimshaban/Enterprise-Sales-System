using EnterpriseSalesSystem.DataLayer.Context;
using EnterpriseSalesSystem.DataLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EnterpriseSalesSystem.ServiceLayer.Services;

public class ProductService
{
    private readonly ApplicationDbContext _db;

    public ProductService()
    {
        _db = new ApplicationDbContext();
    }

    // ── READ ────────────────────────────────────────
    public List<Product> GetAll()
    {
        return _db.Products
                  .Include(p => p.ProductLine)
                  .OrderBy(p => p.Name)
                  .ToList();
    }

    public Product? GetByCode(string code)
    {
        return _db.Products
                  .Include(p => p.ProductLine)
                  .FirstOrDefault(p => p.Code == code);
    }

    public List<Product> GetByProductLine(int productLineId)
    {
        return _db.Products
                  .Where(p => p.ProductLineID == productLineId)
                  .OrderBy(p => p.Name)
                  .ToList();
    }

    // Returns only products that still have stock (used when adding order items)
    public List<Product> GetInStock()
    {
        return _db.Products
                  .Where(p => p.QtyInStock > 0)
                  .OrderBy(p => p.Name)
                  .ToList();
    }

    // ── CREATE ──────────────────────────────────────
    public void Add(Product product)
    {
        if (_db.Products.Any(p => p.Code == product.Code))
            throw new InvalidOperationException($"Product with code '{product.Code}' already exists.");

        ValidateProduct(product);

        _db.Products.Add(product);
        _db.SaveChanges();
    }

    // ── UPDATE ──────────────────────────────────────
    public void Update(Product product)
    {
        var existing = _db.Products.Find(product.Code)
            ?? throw new InvalidOperationException($"Product '{product.Code}' not found.");

        ValidateProduct(product);

        existing.Name = product.Name;
        existing.ProductLineID = product.ProductLineID;
        existing.Scale = product.Scale;
        existing.Vendor = product.Vendor;
        existing.PdtDescription = product.PdtDescription;
        existing.QtyInStock = product.QtyInStock;
        existing.BuyPrice = product.BuyPrice;
        existing.MSRP = product.MSRP;

        _db.SaveChanges();
    }

    // ── DELETE ──────────────────────────────────────
    public void Delete(string code)
    {
        var product = _db.Products.Find(code)
            ?? throw new InvalidOperationException($"Product '{code}' not found.");

        bool isInOrders = _db.OrderProducts.Any(op => op.ProductCode == code);
        if (isInOrders)
            throw new InvalidOperationException(
                "Cannot delete this product because it exists in one or more orders.");

        _db.Products.Remove(product);
        _db.SaveChanges();
    }

    // ── STOCK MANAGEMENT ────────────────────────────
    // Called by OrderService when an order is saved
    public void DecreaseStock(string code, int qty)
    {
        var product = _db.Products.Find(code)
            ?? throw new InvalidOperationException($"Product '{code}' not found.");

        if (product.QtyInStock < qty)
            throw new InvalidOperationException(
                $"Insufficient stock for '{product.Name}'. " +
                $"Available: {product.QtyInStock}, Requested: {qty}.");

        product.QtyInStock -= qty;
        _db.SaveChanges();
    }

    // Called by OrderService when an order item is removed or order is cancelled
    public void RestoreStock(string code, int qty)
    {
        var product = _db.Products.Find(code)
            ?? throw new InvalidOperationException($"Product '{code}' not found.");

        product.QtyInStock += qty;
        _db.SaveChanges();
    }

    // ── VALIDATION ──────────────────────────────────
    private void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Code))
            throw new ArgumentException("Product code is required.");

        if (string.IsNullOrWhiteSpace(product.Name))
            throw new ArgumentException("Product name is required.");

        if (product.QtyInStock < 0)
            throw new ArgumentException("Quantity in stock cannot be negative.");

        if (product.BuyPrice <= 0)
            throw new ArgumentException("Buy price must be greater than zero.");
    }
}
