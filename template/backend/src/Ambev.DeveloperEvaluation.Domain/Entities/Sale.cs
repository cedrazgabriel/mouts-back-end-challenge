using Ambev.DeveloperEvaluation.Common.Validation;
using Ambev.DeveloperEvaluation.Domain.Common;
using Ambev.DeveloperEvaluation.Domain.Validation;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a sale aggregate with customer, branch and product denormalized data.
/// </summary>
public class Sale : BaseEntity
{
    private readonly List<SaleItem> _items = [];

    public string SaleNumber { get; private set; } = string.Empty;
    public DateTime SaleDate { get; private set; }
    public Guid CustomerId { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public Guid BranchId { get; private set; }
    public string BranchName { get; private set; } = string.Empty;
    public decimal TotalAmount => Items.Where(item => !item.IsCancelled).Sum(item => item.TotalAmount);
    public bool IsCancelled { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }
    public DateTime? CancelledAt { get; private set; }
    public IReadOnlyCollection<SaleItem> Items => _items;

    public Sale()
    {
        CreatedAt = DateTime.UtcNow;
    }

    public Sale(
        string saleNumber,
        DateTime saleDate,
        Guid customerId,
        string customerName,
        Guid branchId,
        string branchName,
        IEnumerable<SaleItem> items) : this()
    {
        SetHeader(saleNumber, saleDate, customerId, customerName, branchId, branchName);
        ReplaceItems(items);
    }

    public void Update(
        string saleNumber,
        DateTime saleDate,
        Guid customerId,
        string customerName,
        Guid branchId,
        string branchName,
        IEnumerable<SaleItem> items)
    {
        if (IsCancelled)
            throw new InvalidOperationException("Cancelled sales cannot be updated");

        SetHeader(saleNumber, saleDate, customerId, customerName, branchId, branchName);
        ReplaceItems(items);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        if (IsCancelled)
            return;

        IsCancelled = true;
        CancelledAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;

        foreach (var item in _items.Where(item => !item.IsCancelled))
            item.Cancel();
    }

    public void CancelItem(Guid itemId)
    {
        if (IsCancelled)
            throw new InvalidOperationException("Cancelled sales cannot have items cancelled");

        var item = _items.FirstOrDefault(currentItem => currentItem.Id == itemId);
        if (item is null)
            throw new KeyNotFoundException($"Sale item with ID {itemId} not found");

        item.Cancel();
        UpdatedAt = DateTime.UtcNow;
    }

    public ValidationResultDetail Validate()
    {
        var validator = new SaleValidator();
        var result = validator.Validate(this);
        return new ValidationResultDetail
        {
            IsValid = result.IsValid,
            Errors = result.Errors.Select(error => (ValidationErrorDetail)error)
        };
    }

    private void SetHeader(
        string saleNumber,
        DateTime saleDate,
        Guid customerId,
        string customerName,
        Guid branchId,
        string branchName)
    {
        SaleNumber = saleNumber;
        SaleDate = NormalizeUtc(saleDate);
        CustomerId = customerId;
        CustomerName = customerName;
        BranchId = branchId;
        BranchName = branchName;
    }

    private void ReplaceItems(IEnumerable<SaleItem> items)
    {
        var itemList = items.ToList();
        if (itemList.Count == 0)
            throw new InvalidOperationException("Sale must contain at least one item");

        _items.Clear();
        _items.AddRange(itemList);
    }

    private static DateTime NormalizeUtc(DateTime dateTime)
    {
        return dateTime.Kind switch
        {
            DateTimeKind.Utc => dateTime,
            DateTimeKind.Local => dateTime.ToUniversalTime(),
            _ => DateTime.SpecifyKind(dateTime, DateTimeKind.Utc)
        };
    }
}
