using UnityEngine;

public static class SaveSystem
{
    public static void Save<T>(string key, T data) =>
        PlayerPrefs.SetString(key, JsonUtility.ToJson(data));

    public static T Load<T>(string key, T fallback = default)
    {
        var json = PlayerPrefs.GetString(key, string.Empty);
        return string.IsNullOrEmpty(json) ? fallback : JsonUtility.FromJson<T>(json);
    }
}
