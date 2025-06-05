namespace Ferp.Common;
class Storage : IStorage {
    public bool Get(string key, bool defaultValue) => Preferences.Get(key, defaultValue);
    public void Set(string key, bool value) => Preferences.Set(key, value);
    public int Get(string key, int defaultValue) => Preferences.Get(key, defaultValue);
    public void Set(string key, int value) => Preferences.Set(key, value);
    public float Get(string key, float defaultValue) => Preferences.Get(key, defaultValue);
    public void Set(string key, float value) => Preferences.Set(key, value);
    public string Get(string key, string defaultValue) => Preferences.Get(key, defaultValue);
    public void Set(string key, string value) => Preferences.Set(key, value);
}
