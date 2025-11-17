using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Manages the UI display and updates based on API data
/// Implements clean separation between data and presentation
/// </summary>
public class UIManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private GameObject dataPanel;
    [SerializeField] private GameObject errorPanel;
    [SerializeField] private TextMeshProUGUI errorText;

    [Header("Player Info")]
    [SerializeField] private TextMeshProUGUI playerNameText;
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI positionText;

    [Header("Inventory")]
    [SerializeField] private Transform inventoryContainer;
    [SerializeField] private GameObject inventoryItemPrefab;

    [Header("Metadata")]
    [SerializeField] private TextMeshProUGUI metadataText;

    [Header("Controls")]
    [SerializeField] private Button refreshButton;

    private List<GameObject> inventoryItemInstances = new List<GameObject>();

    private void Start()
    {
        // Subscribe to API events
        ApiManager.Instance.OnDataLoaded += DisplayData;
        ApiManager.Instance.OnDataLoadError += DisplayError;

        // Setup refresh button
        if (refreshButton != null)
        {
            refreshButton.onClick.AddListener(OnRefreshClicked);
        }

        // Initial data load
        LoadData();
    }

    private void OnDestroy()
    {
        // Unsubscribe from events to prevent memory leaks
        if (ApiManager.Instance != null)
        {
            ApiManager.Instance.OnDataLoaded -= DisplayData;
            ApiManager.Instance.OnDataLoadError -= DisplayError;
        }

        if (refreshButton != null)
        {
            refreshButton.onClick.RemoveListener(OnRefreshClicked);
        }
    }

    /// <summary>
    /// Initiates data loading and shows loading state
    /// </summary>
    private void LoadData()
    {
        ShowLoadingState();
        ApiManager.Instance.FetchData();
    }

    /// <summary>
    /// Event handler for refresh button
    /// </summary>
    private void OnRefreshClicked()
    {
        Debug.Log("Refresh button clicked");
        LoadData();
    }

    /// <summary>
    /// Displays the fetched data in the UI
    /// </summary>
    private void DisplayData(ApiResponse apiResponse)
    {
        ShowDataState();

        // Display player information
        DisplayPlayerInfo(apiResponse.record);

        // Display inventory
        DisplayInventory(apiResponse.record.inventory);

        // Display metadata
        DisplayMetadata(apiResponse.metadata);
    }

    /// <summary>
    /// Updates player information UI elements
    /// </summary>
    private void DisplayPlayerInfo(PlayerRecord player)
    {
        if (playerNameText != null)
            playerNameText.text = player.playerName;

        if (levelText != null)
            levelText.text = $"Level {player.level}";

        if (healthText != null)
            healthText.text = $"Health: {player.health:F1}/100";

        if (healthBar != null)
        {
            healthBar.maxValue = 100f;
            healthBar.value = player.health;
        }

        if (positionText != null)
            positionText.text = $"Position: {player.position}";
    }

    /// <summary>
    /// Creates and displays inventory items in scrollable view
    /// </summary>
    private void DisplayInventory(List<InventoryItem> inventory)
    {
        // Clear existing inventory items
        ClearInventory();

        if (inventoryContainer == null || inventoryItemPrefab == null)
        {
            Debug.LogError("Inventory container or prefab not assigned!");
            return;
        }

        // Create UI element for each inventory item
        foreach (var item in inventory)
        {
            GameObject itemObject = Instantiate(inventoryItemPrefab, inventoryContainer);
            inventoryItemInstances.Add(itemObject);

            // Find and populate text components
            TextMeshProUGUI[] texts = itemObject.GetComponentsInChildren<TextMeshProUGUI>();
            
            if (texts.Length >= 4)
            {
                texts[0].text = item.itemName;
                texts[1].text = $"Qty: {item.quantity}";
                texts[2].text = $"Weight: {item.weight:F1}";
                texts[3].text = $"Total: {item.TotalWeight:F1}";
            }
        }
    }

    /// <summary>
    /// Displays metadata information
    /// </summary>
    private void DisplayMetadata(Metadata metadata)
    {
        if (metadataText != null)
        {
            string metaInfo = $"<b>Data Info</b>\n" +
                            $"ID: {metadata.id}\n" +
                            $"Name: {metadata.name}\n" +
                            $"Created: {FormatDate(metadata.createdAt)}\n" +
                            $"Privacy: {(metadata.@private ? "Private" : "Public")}";
            metadataText.text = metaInfo;
        }
    }

    /// <summary>
    /// Formats ISO date string to readable format
    /// </summary>
    private string FormatDate(string isoDate)
    {
        if (System.DateTime.TryParse(isoDate, out System.DateTime date))
        {
            return date.ToString("MMM dd, yyyy");
        }
        return isoDate;
    }

    /// <summary>
    /// Clears all inventory item instances
    /// </summary>
    private void ClearInventory()
    {
        foreach (var item in inventoryItemInstances)
        {
            if (item != null)
                Destroy(item);
        }
        inventoryItemInstances.Clear();
    }

    /// <summary>
    /// Displays error message
    /// </summary>
    private void DisplayError(string error)
    {
        ShowErrorState();
        if (errorText != null)
            errorText.text = $"Error loading data:\n{error}";
    }

    // State management methods
    private void ShowLoadingState()
    {
        SetPanelActive(loadingPanel, true);
        SetPanelActive(dataPanel, false);
        SetPanelActive(errorPanel, false);
    }

    private void ShowDataState()
    {
        SetPanelActive(loadingPanel, false);
        SetPanelActive(dataPanel, true);
        SetPanelActive(errorPanel, false);
    }

    private void ShowErrorState()
    {
        SetPanelActive(loadingPanel, false);
        SetPanelActive(dataPanel, false);
        SetPanelActive(errorPanel, true);
    }

    private void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null)
            panel.SetActive(active);
    }
}