using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Enhanced UI Manager with sorting and filtering capabilities
/// This is an optional upgrade to the base UIManager
/// </summary>
public class EnhancedUIManager : MonoBehaviour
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
    [SerializeField] private TMP_Dropdown sortDropdown;
    [SerializeField] private TMP_InputField searchInput;
    [SerializeField] private TextMeshProUGUI totalWeightText;
    [SerializeField] private TextMeshProUGUI totalItemsText;

    [Header("Metadata")]
    [SerializeField] private TextMeshProUGUI metadataText;

    [Header("Controls")]
    [SerializeField] private Button refreshButton;
    [SerializeField] private Toggle ascendingToggle;

    private List<GameObject> inventoryItemInstances = new List<GameObject>();
    private ApiResponse currentData;
    private List<InventoryItem> currentInventory;

    private void Start()
    {
        // Subscribe to API events
        ApiManager.Instance.OnDataLoaded += DisplayData;
        ApiManager.Instance.OnDataLoadError += DisplayError;

        // Setup UI controls
        SetupControls();

        // Initial data load
        LoadData();
    }

    private void OnDestroy()
    {
        // Unsubscribe from events
        if (ApiManager.Instance != null)
        {
            ApiManager.Instance.OnDataLoaded -= DisplayData;
            ApiManager.Instance.OnDataLoadError -= DisplayError;
        }

        // Remove listeners
        if (refreshButton != null)
            refreshButton.onClick.RemoveListener(OnRefreshClicked);

        if (sortDropdown != null)
            sortDropdown.onValueChanged.RemoveListener(OnSortChanged);

        if (searchInput != null)
            searchInput.onValueChanged.RemoveListener(OnSearchChanged);

        if (ascendingToggle != null)
            ascendingToggle.onValueChanged.RemoveListener(OnSortOrderChanged);
    }

    private void SetupControls()
    {
        // Refresh button
        if (refreshButton != null)
            refreshButton.onClick.AddListener(OnRefreshClicked);

        // Sort dropdown
        if (sortDropdown != null)
        {
            sortDropdown.ClearOptions();
            sortDropdown.AddOptions(new List<string> 
            { 
                "Name", 
                "Quantity", 
                "Weight", 
                "Total Weight" 
            });
            sortDropdown.onValueChanged.AddListener(OnSortChanged);
        }

        // Search input
        if (searchInput != null)
            searchInput.onValueChanged.AddListener(OnSearchChanged);

        // Sort order toggle
        if (ascendingToggle != null)
            ascendingToggle.onValueChanged.AddListener(OnSortOrderChanged);
    }

    private void LoadData()
    {
        ShowLoadingState();
        ApiManager.Instance.FetchData();
    }

    private void OnRefreshClicked()
    {
        Debug.Log("Refresh button clicked");
        LoadData();
    }

    private void DisplayData(ApiResponse apiResponse)
    {
        currentData = apiResponse;
        currentInventory = new List<InventoryItem>(apiResponse.record.inventory);
        
        ShowDataState();
        DisplayPlayerInfo(apiResponse.record);
        ApplyFiltersAndDisplay();
        DisplayMetadata(apiResponse.metadata);
    }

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

    private void ApplyFiltersAndDisplay()
    {
        if (currentInventory == null) return;

        List<InventoryItem> filteredInventory = new List<InventoryItem>(currentInventory);

        // Apply search filter
        if (searchInput != null && !string.IsNullOrEmpty(searchInput.text))
        {
            filteredInventory = DataFilter.SearchByName(filteredInventory, searchInput.text);
        }

        // Apply sorting
        if (sortDropdown != null)
        {
            DataFilter.SortBy sortBy = (DataFilter.SortBy)sortDropdown.value;
            bool ascending = ascendingToggle != null ? ascendingToggle.isOn : true;
            filteredInventory = DataFilter.SortInventory(filteredInventory, sortBy, ascending);
        }

        DisplayInventory(filteredInventory);
        UpdateInventoryStats(filteredInventory);
    }

    private void DisplayInventory(List<InventoryItem> inventory)
    {
        ClearInventory();

        if (inventoryContainer == null || inventoryItemPrefab == null)
        {
            Debug.LogError("Inventory container or prefab not assigned!");
            return;
        }

        foreach (var item in inventory)
        {
            GameObject itemObject = Instantiate(inventoryItemPrefab, inventoryContainer);
            inventoryItemInstances.Add(itemObject);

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

    private void UpdateInventoryStats(List<InventoryItem> inventory)
    {
        if (totalWeightText != null)
        {
            float total = DataFilter.GetTotalInventoryWeight(inventory);
            totalWeightText.text = $"Total Weight: {total:F1}";
        }

        if (totalItemsText != null)
        {
            int total = DataFilter.GetTotalItemCount(inventory);
            totalItemsText.text = $"Total Items: {total}";
        }
    }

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

    private string FormatDate(string isoDate)
    {
        if (System.DateTime.TryParse(isoDate, out System.DateTime date))
        {
            return date.ToString("MMM dd, yyyy");
        }
        return isoDate;
    }

    private void ClearInventory()
    {
        foreach (var item in inventoryItemInstances)
        {
            if (item != null)
                Destroy(item);
        }
        inventoryItemInstances.Clear();
    }

    private void DisplayError(string error)
    {
        ShowErrorState();
        if (errorText != null)
            errorText.text = $"Error loading data:\n{error}";
    }

    private void OnSortChanged(int value)
    {
        ApplyFiltersAndDisplay();
    }

    private void OnSearchChanged(string searchTerm)
    {
        ApplyFiltersAndDisplay();
    }

    private void OnSortOrderChanged(bool isAscending)
    {
        ApplyFiltersAndDisplay();
    }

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