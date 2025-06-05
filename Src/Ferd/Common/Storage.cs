namespace Ferd.Common;
//IStorage
public interface IStorage {
    public bool Get(string key, bool defaultValue);
    public void Set(string key, bool value);
    public int Get(string key, int defaultValue);
    public void Set(string key, int value);
    public float Get(string key, float defaultValue);
    public void Set(string key, float value);
    public string Get(string key, string defaultValue);
    public void Set(string key, string value);
}
