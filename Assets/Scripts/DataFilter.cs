using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Provides filtering and sorting functionality for inventory data
/// Uses LINQ for efficient data manipulation
/// </summary>
public static class DataFilter
{
    /// <summary>
    /// Sort options for inventory items
    /// </summary>
    public enum SortBy
    {
        Name,
        Quantity,
        Weight,
        TotalWeight
    }

    /// <summary>
    /// Sorts inventory items based on specified criteria
    /// </summary>
    public static List<InventoryItem> SortInventory(List<InventoryItem> inventory, SortBy sortBy, bool ascending = true)
    {
        if (inventory == null || inventory.Count == 0)
            return inventory;

        IEnumerable<InventoryItem> sorted = sortBy switch
        {
            SortBy.Name => ascending 
                ? inventory.OrderBy(item => item.itemName) 
                : inventory.OrderByDescending(item => item.itemName),
            
            SortBy.Quantity => ascending 
                ? inventory.OrderBy(item => item.quantity) 
                : inventory.OrderByDescending(item => item.quantity),
            
            SortBy.Weight => ascending 
                ? inventory.OrderBy(item => item.weight) 
                : inventory.OrderByDescending(item => item.weight),
            
            SortBy.TotalWeight => ascending 
                ? inventory.OrderBy(item => item.TotalWeight) 
                : inventory.OrderByDescending(item => item.TotalWeight),
            
            _ => inventory
        };

        return sorted.ToList();
    }

    /// <summary>
    /// Filters inventory items by minimum quantity
    /// </summary>
    public static List<InventoryItem> FilterByMinQuantity(List<InventoryItem> inventory, int minQuantity)
    {
        return inventory?.Where(item => item.quantity >= minQuantity).ToList();
    }

    /// <summary>
    /// Filters inventory items by maximum weight
    /// </summary>
    public static List<InventoryItem> FilterByMaxWeight(List<InventoryItem> inventory, float maxWeight)
    {
        return inventory?.Where(item => item.weight <= maxWeight).ToList();
    }

    /// <summary>
    /// Searches inventory by item name (case-insensitive)
    /// </summary>
    public static List<InventoryItem> SearchByName(List<InventoryItem> inventory, string searchTerm)
    {
        if (string.IsNullOrEmpty(searchTerm))
            return inventory;

        return inventory?.Where(item => 
            item.itemName.ToLower().Contains(searchTerm.ToLower())).ToList();
    }

    /// <summary>
    /// Gets total inventory weight using LINQ aggregation
    /// </summary>
    public static float GetTotalInventoryWeight(List<InventoryItem> inventory)
    {
        return inventory?.Sum(item => item.TotalWeight) ?? 0f;
    }

    /// <summary>
    /// Gets total item count using LINQ aggregation
    /// </summary>
    public static int GetTotalItemCount(List<InventoryItem> inventory)
    {
        return inventory?.Sum(item => item.quantity) ?? 0;
    }
}