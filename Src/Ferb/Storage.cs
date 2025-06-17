using Ferd.Common;

namespace Ferb;
class Storage(Blazored.LocalStorage.ISyncLocalStorageService localStorage) : IStorage {
    T GetStruct<T>(string key, T defaultValue) where T : struct => localStorage.ContainKey(key) ? localStorage.GetItem<T>(key) : defaultValue;
    public bool Get(string key, bool defaultValue) => GetStruct(key, defaultValue);
    public int Get(string key, int defaultValue) => GetStruct(key, defaultValue);
    public float Get(string key, float defaultValue) => GetStruct(key, defaultValue);
    public string Get(string key, string defaultValue) => localStorage.ContainKey(key) ? localStorage.GetItemAsString(key) ?? string.Empty : defaultValue;

    public void Set(string key, bool value) => localStorage.SetItem(key, value);
    public void Set(string key, int value) => localStorage.SetItem(key, value);
    public void Set(string key, float value) => localStorage.SetItem(key, value);
    public void Set(string key, string value) => localStorage.SetItemAsString(key, value);
}
