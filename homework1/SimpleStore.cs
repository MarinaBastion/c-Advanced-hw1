namespace SimpleStore;
public class SimpleStore
{
    public Dictionary<string, byte[]> _dictionaryStore = new Dictionary<string, byte[]>();
    // добавляет или обновляет значение по ключу.
    void Set(string key, byte[] value)
    {
        try
        {
            _dictionaryStore.Add(key, value);
        }
        catch (ArgumentException)
        {
            _dictionaryStore[key] = value;
            
        }
    }
    //возвращает значение по ключу или null, если ключ не найден.
    byte[]? Get(string key)
    {
        byte[]? value = null;
        if (_dictionaryStore.TryGetValue(key, out value))
        {
            return value;
        }
        else
        {
            return null;
        }
    }
    void Delete(string key)
    {
        if (_dictionaryStore.ContainsKey("doc"))
        {
             _dictionaryStore.Remove("doc");
        }
    }
    
}
