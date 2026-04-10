using EnterpriseSalesSystem.DataLayer.Context;
using EnterpriseSalesSystem.DataLayer.Models;
using Microsoft.EntityFrameworkCore;


namespace EnterpriseSalesSystem.ServiceLayer.Services;

public class OrderService
{
    private readonly ApplicationDbContext _db;

    public OrderService()
    {
        _db = new ApplicationDbContext();
    }

    // ── READ ────────────────────────────────────────
    public List<Order> GetAll()
    {
        return _db.Orders
                  .Include(o => o.Customer)
                  .Include(o => o.OrderProducts)
                      .ThenInclude(op => op.Product)
                  .OrderByDescending(o => o.OrderDate)
                  .ToList();
    }

    public Order? GetById(int id)
    {
        return _db.Orders
                  .Include(o => o.Customer)
                  .Include(o => o.OrderProducts)
                      .ThenInclude(op => op.Product)
                  .FirstOrDefault(o => o.ID == id);
    }

    public List<Order> GetByCustomer(int customerId)
    {
        return _db.Orders
                  .Include(o => o.OrderProducts)
                      .ThenInclude(op => op.Product)
                  .Where(o => o.CustomerID == customerId)
                  .OrderByDescending(o => o.OrderDate)
                  .ToList();
    }

    // ── CREATE ──────────────────────────────────────
    // Saves the order header + all its items in one transaction
    // Also decreases stock for each product
    public void Add(Order order, List<OrderProduct> items)
    {
        if (items == null || items.Count == 0)
            throw new InvalidOperationException("An order must have at least one item.");

        ValidateOrderHeader(order);

        // Validate stock for every item before touching the database
        foreach (var item in items)
            ValidateStockAvailability(item.ProductCode, item.Qty);

        using var transaction = _db.Database.BeginTransaction();
        try
        {
            // 1. Save the order header
            _db.Orders.Add(order);
            _db.SaveChanges();  // generates order.ID

            // 2. Attach items to the saved order and decrease stock
            foreach (var item in items)
            {
                item.OrderID = order.ID;
                _db.OrderProducts.Add(item);

                // Decrease stock
                var product = _db.Products.Find(item.ProductCode)!;
                product.QtyInStock -= item.Qty;
            }

            _db.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;  // re-throw so the form can show the error
        }
    }

    // ── UPDATE ──────────────────────────────────────
    // Updates the order header only (status, dates, comments, customer)
    public void UpdateHeader(Order order)
    {
        var existing = _db.Orders.Find(order.ID)
            ?? throw new InvalidOperationException($"Order {order.ID} not found.");

        if (existing.Status == 2)  // 2 = Shipped — cannot edit a shipped order
            throw new InvalidOperationException(
                "Cannot edit a shipped order. Change status first if needed.");

        ValidateOrderHeader(order);

        existing.CustomerID = order.CustomerID;
        existing.OrderDate = order.OrderDate;
        existing.RequiredDate = order.RequiredDate;
        existing.ShippedDate = order.ShippedDate;
        existing.Status = order.Status;
        existing.Comments = order.Comments;

        _db.SaveChanges();
    }

    // ── ORDER ITEMS ─────────────────────────────────
    public void AddItem(int orderId, OrderProduct item)
    {
        var order = _db.Orders.Find(orderId)
            ?? throw new InvalidOperationException($"Order {orderId} not found.");

        ValidateStockAvailability(item.ProductCode, item.Qty);

        using var transaction = _db.Database.BeginTransaction();
        try
        {
            item.OrderID = orderId;
            _db.OrderProducts.Add(item);

            var product = _db.Products.Find(item.ProductCode)!;
            product.QtyInStock -= item.Qty;

            _db.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public void RemoveItem(int orderProductId)
    {
        var item = _db.OrderProducts.Find(orderProductId)
            ?? throw new InvalidOperationException("Order item not found.");

        using var transaction = _db.Database.BeginTransaction();
        try
        {
            // Restore stock before removing the item
            var product = _db.Products.Find(item.ProductCode)!;
            product.QtyInStock += item.Qty;

            _db.OrderProducts.Remove(item);
            _db.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // ── DELETE ──────────────────────────────────────
    public void Delete(int id)
    {
        var order = _db.Orders
                        .Include(o => o.OrderProducts)
                        .FirstOrDefault(o => o.ID == id)
            ?? throw new InvalidOperationException($"Order {id} not found.");

        if (order.Status == 2)  // 2 = Shipped
            throw new InvalidOperationException(
                "Cannot delete a shipped order.");

        using var transaction = _db.Database.BeginTransaction();
        try
        {
            // Restore stock for every item
            foreach (var item in order.OrderProducts)
            {
                var product = _db.Products.Find(item.ProductCode)!;
                product.QtyInStock += item.Qty;
            }

            // EF Cascade delete removes OrderProducts automatically
            _db.Orders.Remove(order);
            _db.SaveChanges();
            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    // ── HELPERS ─────────────────────────────────────
    public decimal GetOrderTotal(int orderId)
    {
        return _db.OrderProducts
                  .Where(op => op.OrderID == orderId)
                  .Sum(op => op.Qty * op.PriceEach);
    }

    // Status values: 1=Pending, 2=Shipped, 3=Cancelled, 4=On Hold, 5=Disputed
    public static string GetStatusLabel(int status) => status switch
    {
        1 => "Pending",
        2 => "Shipped",
        3 => "Cancelled",
        4 => "On Hold",
        5 => "Disputed",
        _ => "Unknown"
    };

    // ── VALIDATION ──────────────────────────────────
    private void ValidateOrderHeader(Order order)
    {
        if (order.RequiredDate < order.OrderDate)
            throw new ArgumentException("Required date cannot be before the order date.");

        if (order.ShippedDate.HasValue && order.ShippedDate < order.OrderDate)
            throw new ArgumentException("Shipped date cannot be before the order date.");
    }

    private void ValidateStockAvailability(string productCode, int requestedQty)
    {
        var product = _db.Products.Find(productCode)
            ?? throw new InvalidOperationException($"Product '{productCode}' not found.");

        if (product.QtyInStock < requestedQty)
            throw new InvalidOperationException(
                $"Insufficient stock for '{product.Name}'. " +
                $"Available: {product.QtyInStock}, Requested: {requestedQty}.");
    }
}