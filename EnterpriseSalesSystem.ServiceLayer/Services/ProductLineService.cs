using EnterpriseSalesSystem.DataLayer.Context;
using EnterpriseSalesSystem.DataLayer.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace EnterpriseSalesSystem.ServiceLayer.Services;

public class ProductLineService
{
    private readonly ApplicationDbContext _db;

    public ProductLineService()
    {
        _db = new ApplicationDbContext();
    }

    // ── READ ────────────────────────────────────────
    public List<ProductLine> GetAll()
    {
        return _db.ProductLines
                  .OrderBy(pl => pl.ID)
                  .ToList();
    }

    public ProductLine? GetById(int id)
    {
        return _db.ProductLines
                  .Include(pl => pl.Products)
                  .FirstOrDefault(pl => pl.ID == id);
    }

    // ── CREATE ──────────────────────────────────────
    public void Add(ProductLine productLine)
    {
        _db.ProductLines.Add(productLine);
        _db.SaveChanges();
    }

    // ── UPDATE ──────────────────────────────────────
    public void Update(ProductLine productLine)
    {
        var existing = _db.ProductLines.Find(productLine.ID)
            ?? throw new InvalidOperationException($"Product Line {productLine.ID} not found.");

        existing.DescInText = productLine.DescInText;
        existing.DescInHTML = productLine.DescInHTML;
        existing.Image = productLine.Image;

        _db.SaveChanges();
    }

    // ── DELETE ──────────────────────────────────────
    public void Delete(int id)
    {
        var productLine = _db.ProductLines.Find(id)
            ?? throw new InvalidOperationException($"Product Line {id} not found.");

        // Block if products are linked to this line
        bool hasProducts = _db.Products.Any(p => p.ProductLineID == id);
        if (hasProducts)
            throw new InvalidOperationException(
                "Cannot delete this product line because it has products assigned to it. " +
                "Remove or reassign those products first.");

        _db.ProductLines.Remove(productLine);
        _db.SaveChanges();
    }

    // ── HELPERS ─────────────────────────────────────
    public int GetProductCount(int id) =>
        _db.Products.Count(p => p.ProductLineID == id);

}
