using System.Collections;
using Newtonsoft.Json;

namespace EntropyHarvester.Code.Gamedata;

[method: JsonConstructor]
public abstract class GameState<TAmount>(Dictionary<string, TAmount>? items) : IEnumerable<TAmount>, ICollection<TAmount> where TAmount : GameAmount
{
    public Dictionary<string, TAmount> ItemsSerialize => Items;
    [JsonIgnore]
    protected Dictionary<string, TAmount> Items { get; set; } = items ?? [];
    public TAmount this[string key] => Items[key];
    
    [JsonIgnore]
    public abstract Dictionary<string, TAmount> BASE_ITEMS { get; }

    public int Count => Items.Count;

    public bool IsReadOnly => false;

    public void Initialize()
    {
        foreach(TAmount amount in BASE_ITEMS.Values)
        {
            if(!Items.ContainsKey(amount.Key))
            {
                Add(amount);
            }
        }
    }

    public IEnumerator<TAmount> GetEnumerator() => Items.Values.GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public void Add(TAmount item) => Items[item.Key] = item;

    public void Clear() => Items.Clear();

    public bool Contains(TAmount item) => Items.ContainsKey(item.Key);

    public void CopyTo(TAmount[] array, int arrayIndex) => Items.Values.CopyTo(array, arrayIndex);

    public bool Remove(TAmount item) => Items.Remove(item.Key);
}
