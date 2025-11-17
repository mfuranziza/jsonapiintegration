using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Manages API communication and data retrieval
/// Implements singleton pattern for global access
/// </summary>
public class ApiManager : MonoBehaviour
{
    private const string API_URL = "https://api.jsonbin.io/v3/b/6686a992e41b4d34e40d06fa";

    // Events for communication with UI
    public event Action<ApiResponse> OnDataLoaded;
    public event Action<string> OnDataLoadError;

    private static ApiManager _instance;
    public static ApiManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("ApiManager");
                _instance = go.AddComponent<ApiManager>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Initiates the API data fetch process
    /// </summary>
    public void FetchData()
    {
        StartCoroutine(FetchDataCoroutine());
    }

    /// <summary>
    /// Coroutine to fetch and deserialize JSON data from API
    /// </summary>
    private IEnumerator FetchDataCoroutine()
    {
        Debug.Log("Fetching data from API...");

        using (UnityWebRequest request = UnityWebRequest.Get(API_URL))
        {
            // Send request and wait for response
            yield return request.SendWebRequest();

            // Check for errors
            if (request.result == UnityWebRequest.Result.ConnectionError ||
                request.result == UnityWebRequest.Result.ProtocolError)
            {
                string errorMessage = $"Error fetching data: {request.error}";
                Debug.LogError(errorMessage);
                OnDataLoadError?.Invoke(errorMessage);
            }
            else
            {
                // Successfully retrieved data
                string jsonResponse = request.downloadHandler.text;
                Debug.Log($"Received JSON: {jsonResponse}");

                try
                {
                    // Deserialize JSON into C# objects
                    ApiResponse apiResponse = JsonUtility.FromJson<ApiResponse>(jsonResponse);

                    if (apiResponse != null && apiResponse.record != null)
                    {
                        Debug.Log($"Successfully deserialized data for player: {apiResponse.record.playerName}");
                        OnDataLoaded?.Invoke(apiResponse);
                    }
                    else
                    {
                        string error = "Failed to deserialize JSON data";
                        Debug.LogError(error);
                        OnDataLoadError?.Invoke(error);
                    }
                }
                catch (Exception e)
                {
                    string errorMessage = $"JSON parsing error: {e.Message}";
                    Debug.LogError(errorMessage);
                    OnDataLoadError?.Invoke(errorMessage);
                }
            }
        }
    }
}