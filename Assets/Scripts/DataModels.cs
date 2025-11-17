using System;
using System.Collections.Generic;

/// <summary>
/// Root object representing the complete API response
/// </summary>
[Serializable]
public class ApiResponse
{
    public PlayerRecord record;
    public Metadata metadata;
}

/// <summary>
/// Player record containing all player-related data
/// </summary>
[Serializable]
public class PlayerRecord
{
    public string playerName;
    public int level;
    public float health;
    public Position position;
    public List<InventoryItem> inventory;
}

/// <summary>
/// 3D position data structure
/// </summary>
[Serializable]
public class Position
{
    public float x;
    public float y;
    public float z;

    public override string ToString()
    {
        return $"({x}, {y}, {z})";
    }
}

/// <summary>
/// Individual inventory item with properties
/// </summary>
[Serializable]
public class InventoryItem
{
    public string itemName;
    public int quantity;
    public float weight;

    public float TotalWeight => quantity * weight;
}

/// <summary>
/// Metadata about the API record
/// </summary>
[Serializable]
public class Metadata
{
    public string id;
    public bool @private;
    public string createdAt;
    public string name;
}