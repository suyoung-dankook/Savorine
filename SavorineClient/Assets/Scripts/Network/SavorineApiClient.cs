using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class SavorineApiClient : MonoBehaviour
{
    public static SavorineApiClient Instance { get; private set; }

    [Header("Server")]
    public string baseUrl = "http://localhost:5113";

    private string authToken;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        authToken = PlayerPrefs.GetString("auth_token", "");
    }

    public bool HasToken => !string.IsNullOrEmpty(authToken);

    private void SetToken(string token)
    {
        authToken = token;
        PlayerPrefs.SetString("auth_token", token);
        PlayerPrefs.Save();
    }

    public IEnumerator RegisterCoroutine(string username, string password, Action<bool, string> onComplete)
    {
        var reqObj = new RegisterRequest { username = username, password = password };
        string json = JsonUtility.ToJson(reqObj);

        using var www = new UnityWebRequest(baseUrl + "/api/auth/register", "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            onComplete?.Invoke(false, www.error);
        }
        else if (www.responseCode >= 400)
        {
            onComplete?.Invoke(false, www.downloadHandler.text);
        }
        else
        {
            onComplete?.Invoke(true, null);
        }
    }

    public IEnumerator LoginCoroutine(string username, string password, Action<bool, string> onComplete)
    {
        var reqObj = new LoginRequest { username = username, password = password };
        string json = JsonUtility.ToJson(reqObj);

        using var www = new UnityWebRequest(baseUrl + "/api/auth/login", "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            onComplete?.Invoke(false, www.error);
        }
        else if (www.responseCode >= 400)
        {
            onComplete?.Invoke(false, www.downloadHandler.text);
        }
        else
        {
            var res = JsonUtility.FromJson<LoginResponse>(www.downloadHandler.text);
            SetToken(res.token);
            onComplete?.Invoke(true, null);
        }
    }

    public IEnumerator SaveGameCoroutine(GameContext ctx, Action<bool, string> onComplete = null)
    {
        if (!HasToken)
        {
            onComplete?.Invoke(false, "No auth token");
            yield break;
        }

        var payload = GameStateMapper.FromContext(ctx);
        string json = JsonUtility.ToJson(payload);

        using var www = new UnityWebRequest(baseUrl + "/api/gamestate", "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");
        www.SetRequestHeader("Authorization", "Bearer " + authToken);

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            onComplete?.Invoke(false, www.error);
        }
        else if (www.responseCode == 401)
        {
            onComplete?.Invoke(false, "Unauthorized");
        }
        else if (www.responseCode >= 400)
        {
            onComplete?.Invoke(false, www.downloadHandler.text);
        }
        else
        {
            onComplete?.Invoke(true, null);
        }
    }

    public IEnumerator LoadGameCoroutine(
        RecipeData[] recipes,
        AnimalData[] animals,
        FurnitureData[] furnitures,
        IngredientData[] ingredients,
        Action<bool, string> onComplete = null)
    {
        if (!HasToken)
        {
            onComplete?.Invoke(false, "No auth token");
            yield break;
        }

        using var www = UnityWebRequest.Get(baseUrl + "/api/gamestate");
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Authorization", "Bearer " + authToken);

        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            onComplete?.Invoke(false, www.error);
        }
        else if (www.responseCode == 404)
        {
            onComplete?.Invoke(true, null);
        }
        else if (www.responseCode == 401)
        {
            onComplete?.Invoke(false, "Unauthorized");
        }
        else if (www.responseCode >= 400)
        {
            onComplete?.Invoke(false, www.downloadHandler.text);
        }
        else
        {
            string json = www.downloadHandler.text;
            var payload = JsonUtility.FromJson<GameStatePayload>(json);
            GameStateMapper.ApplyToContext(
                payload,
                GameContext.Instance,
                recipes,
                animals,
                furnitures,
                ingredients
            );

            onComplete?.Invoke(true, null);
        }
    }
}
